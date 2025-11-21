namespace RPM
{
    using System;

    class Program
    {
        static void Main(string[] args)
        {
            // ===== 회전 가속도 계산기 =====

            // 1. 목표 RPM 입력
            Console.Write("목표 RPM을 입력하세요: ");
            int targetRpm = int.Parse(Console.ReadLine());

            // 2. 가속 시간 입력(초 단위)
            Console.Write("가속 시간을 입력하세요(초): ");
            int accelTime = int.Parse(Console.ReadLine());

            // 0초에서부터 모터 시작
            int currentRpm = 0;

            // 초당 RPM 증가량 계산
            int rpmPerSecond = targetRpm / accelTime;

            Console.WriteLine("\n=== 모터 가속 시작! ===");

            // 3. 반복문으로 매초 RPM 증가
            for (int i = 1; i <= accelTime; i++)
            {
                currentRpm += rpmPerSecond;  // RPM 증가

                // 현재 진행 상태 출력
                Console.WriteLine($"{i}초 경과 → 현재 RPM: {currentRpm}");
            }

            Console.WriteLine("=========================");
            Console.WriteLine($"목표 가속 시간 도달! 최종 RPM: {currentRpm}");
            Console.WriteLine("=========================");
        }
    }

}
