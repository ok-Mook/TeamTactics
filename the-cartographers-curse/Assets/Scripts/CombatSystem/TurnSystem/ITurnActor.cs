
public interface ITurnActor
{
    void BeginTurn();
    void EndTurn();
    bool HasFinishedTurn { get; }
}