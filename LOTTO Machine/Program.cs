static void LottoDraw_Basic()
{
    Console.Write("로또를 몇 번 추첨할까요? : ");
    int count = int.Parse(Console.ReadLine());

    Random rand = new Random();

    for (int i = 0; i < count; i++)
    {
        int[] lotto = new int[6];   // 로또 번호 6개 저장
        int index = 0;              // 현재까지 저장된 숫자 개수

        while (index < 6)
        {
            int num = rand.Next(1, 47);  // 1~46 숫자 하나 뽑기
            bool isDuplicate = false;    // 중복인지 아닌지 표시하는 변수

            // 지금까지 뽑은 숫자들과 비교
            for (int j = 0; j < index; j++)
            {
                if (lotto[j] == num)
                {
                    isDuplicate = true;  // 같은 숫자가 있다 → 중복이다!
                }
            }

            // 중복이 아니면 배열에 저장
            if (isDuplicate == false)
            {
                lotto[index] = num;
                index++;
            }
        }

        // 정렬하기
        Array.Sort(lotto);

        Console.WriteLine($"{i + 1}회차 : {string.Join(", ", lotto)}");
    }
}
