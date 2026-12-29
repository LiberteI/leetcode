/*
    time: nlogn
    space:nlogn
*/
public class MaxBoxOnTruck1710 {
    public int MaximumUnits(int[][] boxTypes, int truckSize) {
        Array.Sort(boxTypes, (a, b) => b[1].CompareTo(a[1]));
        int total = 0;
        for(int i = 0; i < boxTypes.Length; i ++){
            if(truckSize == 0){
                return total;
            }

            int curBoxCount = boxTypes[i][0];

            if(truckSize >= curBoxCount){
                truckSize -= curBoxCount;
                total += curBoxCount * boxTypes[i][1];
            }
            else{
                total += truckSize * boxTypes[i][1];

                return total;
            }
        }

        return total;
    }
}