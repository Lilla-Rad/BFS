using System;

class Program
{
    private static int[,] adjMatrix;
    private static int nodes;

    static void connections(int a, int b)
    {
        adjMatrix[a, b] = 1;
        adjMatrix[a, b] = 1;
    }

    static int[] path(int[] prev, int first, int last)
    {
        int[] path = new int[nodes];
        int counter = 0;
        for (int a = last; a != first; a = prev[a])
        {
            path[counter++] = a;
        }
        int[] final = new int[counter];
        for (int i = 0; i < counter; i++)
        {
            final[i] = path[counter - i - 1];
        }

        return final;
    }

    public static int[] shortestBFS(int first, int last, bool[] up)
    {
        var visit = new bool[nodes];
        var prev = new int[nodes];
        var queue = new int[nodes];
        int start = 0;
        int end = 0;

        for (int i = 0; i < nodes; i++)
        {
            prev[i] = -1;
            visit[first] = true;
            queue[end++] = first;

            while (start < end)
            {
                int point = queue[start++];
                if (point == last)
                {
                    return path(prev, first, last);
                }

                for (int next = 0; next < nodes; next++)
                {
                    if (adjMatrix[point, next] == 1 && !visit[next] && up[next])
                    {
                        visit[next] = true;
                        prev[next] = point;
                        queue[end++] = next;
                    }
                }
            }
        }
        Console.WriteLine("Path unavailable.");
        return new int[0];
    }

    static void Main()
    {
        nodes = 7;
        adjMatrix = new int[nodes, nodes];
        connections(0, 1);
        connections(0, 2);
        connections(0, 3);
        connections(1, 4);
        connections(2, 4);
        connections(2, 5);
        connections(3, 6);
        connections(4, 5);
        connections(5, 6);

        bool[] up = { true, true, true, false, true, true, true };
        int[] path = shortestBFS(0, 6, up);
        if (path.Length > 0)
        {
            Console.Write("The shortest path is: ");
            for (int i = 0; i < path.Length; i++)
            {
                Console.Write((char)('A' + path[i]) + " ");
            }
        }
    }
}
