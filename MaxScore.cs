namespace MaxScore
{
	internal class MaxScore
	{
		public static int MaxScoreWithOneReset(int[] input)
		{
			int total = 0, lowestScore = 0;
			for(int i = 0; i < input.Length; ++i)
			{
				total += input[i];
				if (total < lowestScore)
				{
					lowestScore = total;
				}
			}
			return total - lowestScore;
		}
	}
}
