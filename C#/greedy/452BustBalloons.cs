/*
    time: On
    space:O1

    note: 
    1. need to update last end to min of the 2 when overlap
    2. sort before accessing the first element or it messes up the result.
*/
public class Solution {
    public int FindMinArrowShots(int[][] points) {
        /*
            use last end to track overlap
            sort by first element
            idx     overlap?      last end      action
            0                     6             
            1       2 < LE; yes   6             
            2       7 > LE; no    12            count ++
            3       10 < LE; yes  12            
            4       yes           12             
            5                                   count ++
        */
        if(points.Length == 0){
            return 0;
        }

        
        int count = 0;
        Array.Sort(points, (a, b) => a[0].CompareTo(b[0]));
        int lastEnd = points[0][1];

        for(int i = 1; i < points.Length; i ++){
            if(points[i][0] > lastEnd){
                lastEnd = points[i][1];
                count ++;
            }
            else{
                lastEnd = Math.Min(lastEnd, points[i][1]);
            }
        }
        count ++;

        return count;
    }
}