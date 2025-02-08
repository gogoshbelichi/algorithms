NumberContainers obj = new NumberContainers();
//["NumberContainers","find","change","change","change","change","find","change","find"]
//[[],[10],[2,10],[1,10],[3,10],[5,10],[10],[1,20],[10]]
Console.WriteLine( obj.Find(10));
obj.Change(2,10);
obj.Change(1,10);
obj.Change(3,10);
obj.Change(5,10);
Console.WriteLine( obj.Find(10));
obj.Change(1,20);
Console.WriteLine( obj.Find(10));


public class NumberContainers {
    private SortedDictionary<int, SortedSet<int>> numToIndices;
    private Dictionary<int, int> indexToNum;
    public NumberContainers() {
        numToIndices = new SortedDictionary<int, SortedSet<int>>();
        indexToNum = new Dictionary<int, int>();
    }
        
    public void Change(int index, int number) {
        if (indexToNum.ContainsKey(index)) {
            int oldNum = indexToNum[index];
            numToIndices[oldNum].Remove(index);
            if (numToIndices[oldNum].Count == 0) {
                numToIndices.Remove(oldNum);
            }
        }
            
        if (!numToIndices.ContainsKey(number)) {
            numToIndices[number] = new SortedSet<int>();
        }
        numToIndices[number].Add(index);
            
        indexToNum[index] = number;
    }
        
    public int Find(int number) {
        if (numToIndices.ContainsKey(number)) {
            return numToIndices[number].Min;
        }
        return -1;
    }
}

/**
 * Your NumberContainers object will be instantiated and called as such:
 * NumberContainers obj = new NumberContainers();
 * obj.Change(index,number);
 * int param_2 = obj.Find(number);
 */