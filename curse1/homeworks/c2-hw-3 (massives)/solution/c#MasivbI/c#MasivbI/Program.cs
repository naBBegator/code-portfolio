int[] grades = { 5, 4, 5, 3, 2, 5, 4 };
int sum = 0, fives = 0, twos = 0;

for (int i = 0; i < grades.Length; i++)
{
    sum += grades[i];
    if (grades[i] == 5) fives++;
    else if (grades[i] == 2) twos++;
}

double average = (double)sum / grades.Length;
Console.WriteLine($"средний балл: {average:F2}, пятёрки: {fives}, двойки: {twos}");



int[] chisla = { 1, 2, 3, 4, 5 };

Console.Write("обычный порядок: ");
for (int i = 0; i < chisla.Length; i++) Console.Write(chisla[i] + " ");

Console.Write("обратный порядок: ");
for (int i = chisla.Length - 1; i >= 0; i--) Console.Write(chisla[i] + " ");

// чтобы проверить код, закоммитьте одну часть и вторую проверьте, либо наоборот (я думаю вы поняли)
