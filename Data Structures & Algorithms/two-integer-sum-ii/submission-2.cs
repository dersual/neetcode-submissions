public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int i = 0;
        int j = numbers.Length - 1;

        while (i<j) {  
            int diff = target - (numbers[i] + numbers[j]); 
            if (diff > 0) {
                i++;
            } else if (diff < 0) { 
                j--;
            } else{ 
                return [i+1,j+1];
            }
        } 
        return Array.Empty<int>();
    }
}
