namespace DotAndGame.Server.UnitTests
{
    [TestClass]
    public class GameStateTests
    {
        [TestMethod]
        public void AddPlayer_FirstPlayer_AssignsColor()
        {
            var state = new GameState();

            var alex = state.AddPlayer("Alex");

            Assert.IsFalse(string.IsNullOrWhiteSpace(alex.HexColor));
            Assert.IsTrue(alex.HexColor.StartsWith("#"));
        }

        [TestMethod]
        public void AddPlayer_TwoPlayers_AssignsDifferentColors()
        {
            var state = new GameState();

            var alex = state.AddPlayer("Alex");
            var maria = state.AddPlayer("Maria");

            Assert.AreNotEqual(alex.HexColor, maria.HexColor);
        }

        [TestMethod]
        public void AddPoint_ValidPlayer_PreservesPlayerColor()
        {
            var state = new GameState();
            var alex = state.AddPlayer("Alex");

            var point = state.AddPoint(alex.Id, 0.25f, 0.75f);

            Assert.IsNotNull(point);
            Assert.AreEqual(alex.HexColor, point.Color);
        }

        [TestMethod]
        public void AddPoint_ValidPlayer_SetsPointOwnerId()
        {
            var state = new GameState();
            var alex = state.AddPlayer("Alex");

            var point = state.AddPoint(alex.Id, 0.5f, 0.5f);

            Assert.IsNotNull(point);
            Assert.AreEqual(alex.Id, point.PlayerId);
            Assert.IsTrue(state.Points.Any(p => p.PlayerId == alex.Id));
        }

        [TestMethod]
        public void RemovePlayer_OneOfTwoPlayersLeaves_KeepsDisconnectedPlayerPoints()
        {
            var state = new GameState();
            var alex = state.AddPlayer("Alex");
            var maria = state.AddPlayer("Maria");

            state.AddPoint(alex.Id, 0.2f, 0.2f);
            state.AddPoint(maria.Id, 0.8f, 0.8f);

            bool removed = state.RemovePlayer(alex.Id, out bool sessionReset);

            Assert.IsTrue(removed);
            Assert.IsFalse(sessionReset);
            Assert.IsTrue(state.Points.Any(p => p.PlayerId == alex.Id && p.Color == alex.HexColor));
        }

        [TestMethod]
        public void RemovePlayer_OtherPlayersRemain_KeepsAllPointsAndRemainingPlayer()
        {
            var state = new GameState();
            var alex = state.AddPlayer("Alex");
            var maria = state.AddPlayer("Maria");

            state.AddPoint(alex.Id, 0.1f, 0.4f);
            state.AddPoint(maria.Id, 0.6f, 0.9f);

            state.RemovePlayer(alex.Id, out bool sessionReset);

            Assert.IsFalse(sessionReset);
            Assert.AreEqual(1, state.Players.Count);
            Assert.AreEqual(maria.Id, state.Players[0].Id);
            Assert.AreEqual(2, state.Points.Count);
        }

        [TestMethod]
        public void RemovePlayer_LastPlayerLeaves_ClearsPointsAndResetsSession()
        {
            var state = new GameState();
            var alex = state.AddPlayer("Alex");
            var maria = state.AddPlayer("Maria");

            state.AddPoint(alex.Id, 0.3f, 0.3f);
            state.AddPoint(maria.Id, 0.7f, 0.7f);

            state.RemovePlayer(alex.Id, out _);
            bool removedLast = state.RemovePlayer(maria.Id, out bool sessionReset);

            Assert.IsTrue(removedLast);
            Assert.IsTrue(sessionReset);
            Assert.AreEqual(0, state.Players.Count);
            Assert.AreEqual(0, state.Points.Count);
        }

        [TestMethod]
        public void AddPlayer_AfterSessionReset_StartsWithEmptySessionAndValidColor()
        {
            var state = new GameState();
            var alex = state.AddPlayer("Alex");
            state.AddPoint(alex.Id, 0.4f, 0.6f);
            state.RemovePlayer(alex.Id, out bool sessionReset);

            Assert.IsTrue(sessionReset);

            var ivan = state.AddPlayer("Ivan");

            Assert.AreEqual(1, state.Players.Count);
            Assert.AreEqual(0, state.Points.Count);
            Assert.AreEqual("#E74C3C", ivan.HexColor);
        }
    }
}
