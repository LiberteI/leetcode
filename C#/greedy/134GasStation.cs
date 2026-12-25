/*
    Time: O(n)
    Space:O(1)
    note: nested loops can be flattened to one using two pointer
*/
public class GasStation134 {
    public int CanCompleteCircuit(int[] gas, int[] cost) {
        /*
            net = [-2, 3, -2, -2, 4]
            start   action
            0       next = 1
            1       1-2-3 next = 4
            4       4-0-1-2-3 return

            0 1
              1 + 1 % 2 = 0

            0 1 2 1 1 -2 1 -5 -2 -1 -1 3
            0: - next = 1
            1: - 2
            2: 2-3-4-5-6-7
            7: - 8
            8: - 9
            9: - 10
            10:- 11

            -1 -1 2
        */

        int roundTripCount = gas.Length;
        int iter = 0;

        if(gas.Sum() < cost.Sum()){
            return -1;
        }

        for(int i = 0; ;){

            int gasRemain = 0;
            
            // try iterate through round trip
            for(int j = 0; j < roundTripCount; j ++){
                int curIdx = (i + j) % gas.Length;
                int curNetGas = gas[curIdx] - cost[curIdx];

                gasRemain += curNetGas;
                if(j == roundTripCount - 1 && gasRemain >= 0){
                    return i;
                }
                
                if(gasRemain < 0){
                    i = (curIdx + 1) % gas.Length;
                    iter ++;
                    break;
                }
            }
            if(iter == roundTripCount){
                return -1;
            }
        }
        return -1;
    }
}