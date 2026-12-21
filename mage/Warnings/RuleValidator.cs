using System;
using System.Collections.Generic;
using System.Linq;

namespace mage.Warnings;

public class RuleValidator
{
    private readonly List<IClipdataRule> _clipdataRules;
    private readonly List<IRoomObjectRule> _objectRules;
    private readonly int _maxRadius;

    private readonly Room _room;
    private Backgrounds Grid => _room.backgrounds;

    private readonly Dictionary<(int x, int y), List<ClipdataError>> _tileErrors = new();
    private readonly List<RoomObjectError> _objectErrors = new();
    private IReadOnlyList<RuleError> _errors = Array.Empty<RuleError>();

    /// <summary>Clipdata warnings, keyed by tile.</summary>
    public IReadOnlyDictionary<(int x, int y), List<ClipdataError>> TileErrors => _tileErrors;

    /// <summary>Room object warnings.</summary>
    public IReadOnlyList<RoomObjectError> ObjectErrors => _objectErrors;

    /// <summary>
    /// Snapshot of all warnings (clipdata and objects). A new list is created on every
    /// change, so consumers may keep the reference until the next <see cref="ErrorsChanged"/>.
    /// </summary>
    public IReadOnlyList<RuleError> Errors => _errors;

    public event System.Action<RuleValidator>? ErrorsChanged;

    public RuleValidator(Room room, IEnumerable<IClipdataRule> clipdataRules, IEnumerable<IRoomObjectRule> objectRules)
    {
        _room = room;
        _clipdataRules = clipdataRules.Where(r => r.IsActive()).ToList();
        _objectRules = objectRules.Where(r => r.IsActive()).ToList();
        _maxRadius = _clipdataRules.Select(r => r.NeighborhoodRadius).DefaultIfEmpty(0).Max();
    }

    public bool HasErrorAt(int x, int y) =>
        _tileErrors.TryGetValue((x, y), out var list) && list.Count > 0;

    private void Publish()
    {
        _errors = _tileErrors.Values
            .SelectMany(l => l)
            .Cast<RuleError>()
            .Concat(_objectErrors)
            .ToList();
        ErrorsChanged?.Invoke(this);
    }

    #region Clipdata

    private void AddTileError(int x, int y, ClipdataError error)
    {
        if (!_tileErrors.TryGetValue((x, y), out var list))
        {
            list = new List<ClipdataError>();
            _tileErrors[(x, y)] = list;
        }
        list.Add(error);
    }

    private void ValidateTile(int x, int y)
    {
        var ctx = new TileContext { X = x, Y = y, Grid = Grid };
        foreach (var rule in _clipdataRules)
        {
            var error = rule.Check(ctx);
            if (error != null)
                AddTileError(x, y, error);
        }
    }

    private void ValidateAllTiles()
    {
        _tileErrors.Clear();
        if (_clipdataRules.Count == 0) return;

        for (int y = 0; y < Grid.height; y++)
            for (int x = 0; x < Grid.width; x++)
                ValidateTile(x, y);
    }

    /// <summary>
    /// Re-validates the neighborhood around a single changed tile.
    /// </summary>
    public void OnTileChanged(int x, int y) => OnTilesChanged(new[] { (x, y) });

    /// <summary>
    /// Re-validates the union of neighborhoods around many changed tiles.
    /// Use this for fill/paste/brush operations. Object rules are re-run as
    /// well, since they may depend on the clipdata.
    /// </summary>
    public void OnTilesChanged(IEnumerable<(int x, int y)> changedTiles)
    {
        var affected = new HashSet<(int x, int y)>();

        foreach (var (x, y) in changedTiles)
        {
            for (int dy = -_maxRadius; dy <= _maxRadius; dy++)
                for (int dx = -_maxRadius; dx <= _maxRadius; dx++)
                {
                    int tx = x + dx;
                    int ty = y + dy;
                    if (tx >= Grid.width || ty >= Grid.height || tx < 0 || ty < 0) continue;
                    affected.Add((tx, ty));
                }
        }

        foreach (var pos in affected)
            _tileErrors.Remove(pos);

        foreach (var (x, y) in affected)
            ValidateTile(x, y);

        ValidateAllObjects();
        Publish();
    }

    #endregion

    #region Room objects

    private IEnumerable<RoomObjectContext> EnumerateObjects()
    {
        for (int i = 0; i < _room.doorList.Count; i++)
            yield return new RoomObjectContext { Object = _room.doorList[i], Index = i, Room = _room };
        for (int i = 0; i < _room.scrollList.Count; i++)
            yield return new RoomObjectContext { Object = _room.scrollList[i], Index = i, Room = _room };
        for (int i = 0; i < _room.enemyList.Count; i++)
            yield return new RoomObjectContext { Object = _room.enemyList[i], Index = i, Room = _room };
    }

    private void ValidateAllObjects()
    {
        _objectErrors.Clear();
        if (_objectRules.Count == 0) return;

        foreach (var ctx in EnumerateObjects())
            foreach (var rule in _objectRules)
            {
                var error = rule.Check(ctx);
                if (error != null)
                    _objectErrors.Add(error);
            }
    }

    /// <summary>
    /// Re-validates all room objects. Call after a door, scroll or sprite was
    /// added, removed or edited, or when the active enemy list changes.
    /// </summary>
    public void OnObjectsChanged()
    {
        ValidateAllObjects();
        Publish();
    }

    #endregion

    /// <summary>
    /// Full re-validation of the entire room. Use on room load or when
    /// rules change. O(width * height * ruleCount), fine as a one-time
    /// cost, don't call it per edit.
    /// </summary>
    public void ValidateRoom()
    {
        ValidateAllTiles();
        ValidateAllObjects();
        Publish();
    }
}
