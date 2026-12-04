using DotAndGame.Shared;

namespace DotAndGame.Server
{
    public class GameState
    {
        private static readonly string[] DefaultPalette =
        [
            "#E74C3C", "#3498DB", "#2ECC71", "#9B59B6", "#F39C12", "#1ABC9C"
        ];

        private readonly object _lock = new();
        private readonly List<Player> _players = [];
        private readonly List<GamePoint> _points = [];

        public IReadOnlyList<Player> Players
        {
            get { lock (_lock) return _players.ToList(); }
        }

        public IReadOnlyList<GamePoint> Points
        {
            get { lock (_lock) return _points.ToList(); }
        }

        public Player AddPlayer(string name)
        {
            lock (_lock)
            {
                string color = AllocateUniqueColorLocked();

                var player = new Player
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = name.Trim(),
                    HexColor = color
                };

                _players.Add(player);
                return player;
            }
        }

        public bool RemovePlayer(string playerId, out bool sessionReset)
        {
            lock (_lock)
            {
                sessionReset = false;
                int removed = _players.RemoveAll(p => p.Id == playerId);
                if (removed == 0)
                {
                    return false;
                }

                if (_players.Count == 0)
                {
                    ResetSessionLocked();
                    sessionReset = true;
                }

                return true;
            }
        }

        public GamePoint? AddPoint(string playerId, float x, float y)
        {
            if (!float.IsFinite(x) || !float.IsFinite(y) || x < 0 || x > 1 || y < 0 || y > 1)
            {
                return null;
            }

            lock (_lock)
            {
                Player? player = _players.FirstOrDefault(p => p.Id == playerId);
                if (player == null)
                {
                    return null;
                }

                var point = new GamePoint
                {
                    X = x,
                    Y = y,
                    PlayerId = player.Id,
                    Color = player.HexColor
                };

                _points.Add(point);
                return point;
            }
        }

        public void ResetSession()
        {
            lock (_lock)
            {
                ResetSessionLocked();
            }
        }

        private void ResetSessionLocked()
        {
            _players.Clear();
            _points.Clear();
        }

        private string AllocateUniqueColorLocked()
        {
            foreach (string color in DefaultPalette)
            {
                bool usedByPlayer = _players.Any(p => p.HexColor.Equals(color, StringComparison.OrdinalIgnoreCase));
                bool usedByPoint = _points.Any(pt => pt.Color.Equals(color, StringComparison.OrdinalIgnoreCase));

                if (!usedByPlayer && !usedByPoint)
                {
                    return color;
                }
            }

            string candidate;
            do
            {
                int value = Random.Shared.Next(0x1000000);
                candidate = $"#{value:X6}";
            }
            while (_players.Any(p => p.HexColor.Equals(candidate, StringComparison.OrdinalIgnoreCase)) ||
                   _points.Any(pt => pt.Color.Equals(candidate, StringComparison.OrdinalIgnoreCase)));

            return candidate;
        }
    }
}
