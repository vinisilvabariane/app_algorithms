namespace Algoritimos.Services;

public static class ArrayGenerator
{
    public static int[] CreateRandom(int size, int minValue = 1, int maxValue = 1000)
    {
        var array = new int[size];
        for (int i = 0; i < size; i++)
        {
            array[i] = Random.Shared.Next(minValue, maxValue);
        }
        return array;
    }
}
