for (int i = 0; i < 10; i++)
{
  // Console.WriteLine($"Iteration {i}");

  if (i == 7)
  {
    Console.WriteLine($"Iteration {i} - Breaking the loop");
    break;
  }
  else
  {
    Console.WriteLine($"Iteration {i}");
  }
}
