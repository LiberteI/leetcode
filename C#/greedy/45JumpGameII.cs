/*
    time: O(n)
    space:O(1)
*/
public class Solution {
    public int Jump(int[] nums) {
        /*
            2,3,1,1,4
            curIdx       idx-reachable       action
            0            0+1~0+2             idx1 goes to idx1 + 3; idx2 goes to idx2 + 1 thus choose idx1; Jump ++
            1            1+1~1+3             end can be reached; Jump++; end;

            0
            0            0+0                 end is reached; end

            2 3 0 1 4 5 
                                                  
        */
        int jump = 0;
        for(int i = 0; i < nums.Length;){
            // edge cases
            if(i >= nums.Length - 1){
                return jump;
            }
            // find the farthest idx we can go
            int farthest = 0;
            int nextIdx = i;

            int idxReachableEnd = nums[i] + i;
            
            // return early
            if(idxReachableEnd >= nums.Length - 1){
                jump ++;
                return jump;
            }

            for(int j = 1; j <= nums[i]; j ++){
                int curIdx = i + j;

                int curDestIdx = nums[curIdx] + curIdx;
            
                // determine the next idx to jump
                if(curDestIdx > farthest){
                    farthest = curDestIdx;
                    nextIdx = curIdx;
                }
                
            }
            i = nextIdx;
            jump ++;
            
        }
        return jump;

    }
}