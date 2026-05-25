namespace CheckersGame.Models.Enums
{
    //Текущий статус игры
    public enum GameStatus  { Playing, Finished, Draw }
    // Причина окончания игры
    public enum WinReason   { None, NoPieces, NoMoves, Surrender, DrawAgreement, AutoDrawMoves, AutoDrawRepeat }
    // Результат попытки хода
    public enum MoveResultType { Prohibited, SuccessfulMove, SuccessfulCapture, PromotedToKing }
}
