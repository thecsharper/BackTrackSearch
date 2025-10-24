var solver = new AndroidUnlockPatterns();

for (var len = 1; len <= 9; len++)
{
    Console.WriteLine($"Length {len}: {solver.CountPatterns(len)}");
}

public class AndroidUnlockPatterns
{
    // middle[a,b] = the key that lies between a and b, or 0 if none
    private static readonly int[,] middle = new int[10, 10];

    static AndroidUnlockPatterns()
    {
        // initialise the middle table
        int[,] rules = {
            {1,3,2}, {4,6,5}, {7,9,8},
            {1,9,5}, {3,7,5},
            {1,7,4}, {2,8,5}, {3,9,6}
        };
        for (var r = 0; r < rules.GetLength(0); r++)
        {
            int a = rules[r, 0], b = rules[r, 1], m = rules[r, 2];
            middle[a, b] = m;
            middle[b, a] = m;      // symmetric
        }
    }

    private int N;
    private int count;

    private void Dfs(int cur, int usedMask, int depth)
    {
        if (depth == N) { count++; return; }

        for (var nxt = 1; nxt <= 9; nxt++)
        {
            if ((usedMask & (1 << nxt)) != 0) continue;      // already used

            var mid = middle[cur, nxt];
            if (mid != 0 && (usedMask & (1 << mid)) == 0) continue; // illegal jump

            Dfs(nxt, usedMask | (1 << nxt), depth + 1);
        }
    }

    public int CountPatterns(int n)
    {
        if (n < 1 || n > 9) return 0;
        N = n;
        count = 0;

        // start from every possible first key
        for (var first = 1; first <= 9; first++)
        {
            Dfs(first, 1 << first, 1);
        }

        return count;
    }
}