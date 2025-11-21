namespace VariableExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //콘솔창에 "Inch -> mm 변환툴 이라고 출력"
            //숫자를 입력받음
            //변환과정(1inch = 25.4mm)
            //콘솔창에 "입력하신{인치값}은 {결과값}mm입니다.

            //입력받기 함수
            //string inch = Console.ReadLine();
            //문자를 숫자형태로 변환해주는 함수
            //double mm = double.Parse(inch);
            //문자열 표현식
            //string output = $"입력하신{inch}값은 {mm}입니다.";

            Console.WriteLine("Inch -> mm 변환툴");
            Console.WriteLine("변환하고 싶은 Inch 값을 입력해주세요 :");
            string input = Console.ReadLine();

            //형변환 숫자로 만들어줌
            double inch = double.Parse(input);
            double mm = inch * 25.4d;


            Console.Write("변환중");
            Thread.Sleep(1000);
            Console.Write(".");
            Thread.Sleep(1000);
            Console.Write(".");
            Thread.Sleep(1000);
            Console.WriteLine(".");
            Console.WriteLine($"입력하신 {inch}inch값은 {mm}mm입니다.");


            
            


        }
    }
}
