namespace CardGame
{
    public readonly struct CardPlayResult
    {
        public readonly bool IsSuccess;
        public readonly bool IsBlocked;
        public readonly string Message;
        public readonly uint? BlockedByPlayerId;     // кто заблокировал (если IsBlocked == true)
        public readonly uint? FinalTargetId;         // финальная цель после редиректов (если применимо)

        private CardPlayResult(bool success, bool blocked, string message, uint? blockedBy = null, uint? finalTarget = null)
        {
            IsSuccess = success;
            IsBlocked = blocked;
            Message = message;
            BlockedByPlayerId = blockedBy;
            FinalTargetId = finalTarget;
        }

        // Успешное выполнение
        public static CardPlayResult Success(string message, uint? finalTarget = null)
            => new(true, false, message, finalTarget: finalTarget);

        // Заблокировано защитой
        public static CardPlayResult Blocked(uint blockerId)
            => new(false, true, "Attack blocked!", blockerId);

        // Ошибка (не в руке, нельзя сыграть и т.д.)
        public static CardPlayResult Fail(string message)
            => new(false, false, message);
    }
}