/*
    time: nlogn
    space: nlogn
*/
public class NonOverlapIntervals435 {
    public int EraseOverlapIntervals(int[][] intervals) {
        // [1,2],[2,3],[3,4],[1,3]
        // [1,2] [1,3] [2,3] [3,4]
        // 1, 2
        /*
            [starta, enda], [startb, endb]
            2 intervals are overlapping if: startb < enda

            greedy: pick the interval with earlier end

            keep track of the last ending point
        */
        
        Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));

        int removeCount = 0;
        
        int lastEnd = intervals[0][1];
        for(int i = 1; i < intervals.Length; i ++){
            // end-a > start-b
            if(intervals[i][0] < lastEnd){
                // update lastEnd to the earlier one
                if(intervals[i][1] < lastEnd){
                    lastEnd = intervals[i][1];
                    
                }
                removeCount ++;
            }
            // if no overlap
            else{
                lastEnd = intervals[i][1];
            }
        }

        return removeCount;
    }
}