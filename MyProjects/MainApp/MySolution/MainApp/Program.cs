class Program
{
    static void Main(string[] args)
    {
        LogManager.WriteLog("Запуск основной программы");

        // Вызов функций из второстепенных проектов
        var sub1 = new SubProgram1();
        sub1.DoSomething();

        var sub2 = new SubProgram2();
        sub2.PerformTask();

        LogManager.WriteLog("Завершение работы основной программы");
    }
}

