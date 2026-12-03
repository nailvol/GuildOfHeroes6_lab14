public class GameReview {
    public int Id { get; private set; }
    public double ProposedRating { get; private set; }
    public Game? TargetGame { get; private set; }
    public bool IsCompleted { get; private set; }

    public GameReview(int id, double proposedRating) {
        Id = id;

        if (proposedRating < 0) {
            ProposedRating = 0;
        } else if (proposedRating > 10) {
            ProposedRating = 10;
        } else {
            ProposedRating = proposedRating;
        }

        TargetGame = null;
        IsCompleted = false;
    }

    public bool TryStart(Game game) {
        if (IsCompleted) {
            return false;
        }
        if (TargetGame != null) {
            return false;
        }
        if (game.Rating == ProposedRating) {
            return false;
        }

        TargetGame = game;
        return true;
    }

    public bool TryFinish() {
        if (IsCompleted) {
            return false;
        }

        Game? game = TargetGame;
        if (game == null) {
            return false;
        }

        game.updateRating(ProposedRating);
        IsCompleted = true;
        return true;
    }
}
