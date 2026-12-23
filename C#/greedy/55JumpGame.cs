/*
    time: O(n)
    space: O(1)
*/
public class JumpGame55 {
    public bool CanJump(int[] nums) {
        /*
            greedy: measure the largest point we can get to
        */
        int max = 0;
        for(int i = 0; i < nums.Length; i ++){

            if(i > max){
                return false;
            }

            int jump = nums[i];
            int dest = i + jump;
            if(dest > max){
                max = dest;
            }

        }
        return max >= nums.Length - 1;
    }
}