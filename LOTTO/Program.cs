static void LottoDraw()
{
    Console.Write("로또를 몇 번 추첨할까요? : ");
    int count = int.Parse(Console.ReadLine());

    Random rand = new Random();

    for (int i = 0; i < count; i++)
    {
        HashSet<int> lotto = new HashSet<int>();

        // 중복 없이 6개 숫자 뽑기
        while (lotto.Count < 6)
        {
            lotto.Add(rand.Next(1, 47));  // 1~46
        }

        // 결과 정렬
        int[] result = lotto.ToArray();
        Array.Sort(result);

        Console.WriteLine($"{i + 1}회차 : {string.Join(", ", result)}");
    }
}
