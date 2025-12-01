namespace NeonMazeRunner
{
    public static class GameProgress
    {
        // Сохраняет количество собранных звёздочек в сессии (памяти приложения)
        public static int StarsCollected { get; set; } = 0;

        public static void Reset()
        {
            StarsCollected = 0;
        }
    }
}
