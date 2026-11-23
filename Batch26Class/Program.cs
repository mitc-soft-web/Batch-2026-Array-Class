Console.Write("Enter the length of the block: ");
int blocks = int.Parse(Console.ReadLine()!);

Console.Write("Enter the length of the rows: ");
int rows = int.Parse(Console.ReadLine()!);

Console.Write("Enter the length of the columns: ");
int columns = int.Parse(Console.ReadLine()!);


int[,,] threeDArray = new int[blocks, rows, columns];

for (int i = 0; i < blocks; i++)
{
   for (int j = 0; j < rows; j++)
   {
      for (int k = 0; k < columns; k++)
      {
         Console.Write($"Enter elements for Matrix[{i},{j},{k}]: ");
         threeDArray[i, j, k] = int.Parse(Console.ReadLine()!);
      }

      Console.WriteLine();
   }

   Console.WriteLine();
}

for (int i = 0; i < blocks; i++)
{
   for (int j = 0; j < rows; j++)
   {
      for (int k = 0; k < columns; k++)
      {
         Console.Write(threeDArray[i, j, k] + " ");
      }

      Console.WriteLine();
   }

   Console.WriteLine();
}

