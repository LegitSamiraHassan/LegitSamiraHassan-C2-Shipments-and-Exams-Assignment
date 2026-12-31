
result image : 
![result](/ShipmentBenchmarks/result/results.png)

<!-- ps: i put it in a screenshot because it doesnt fit as text here -->

codes for each method :
A  = StringConcat
B = Builder
C = BuilderWithCapacity

## Ranking Tables   

### 10 lines
| Rank | Way | Time (Mean) | Error   | StdDev  | Ratio | Memory (Allocated) | Gen0   | Gen1 | Gen2 |
|------|-----|-------------|-------  |-------- |-------|--------------------|------  |------|------|
| 1    | B   | 384.2 ns    | 7.63 ns | 8.48 ns | 0.77  | 3.42 KB            | 0.8378 | 0    | 0    |
| 2    | C   | 400.3 ns    | 7.64 ns | 6.77 ns | 0.80  | 3.42 KB            | 0.8378 | 0    | 0    |
| 3    | A   | 501.0 ns    | 4.94 ns | 4.62 ns | 1.00  | 6.59 KB            | 1.6117 | 0    | 0    |


### 100 lines
| Rank | Way | Time (Mean) | Error     | StdDev   | Ratio | Memory (Allocated) | Gen0     | Gen1 | Gen2 |
|------|-----|-------------|-------    |--------  |-------|--------------------|------    |------|------|
| 1    | C   | 2,146.3 ns  | 13.63 ns  | 12.09 ns | 0.05  | 26.69 KB           | 6.5346   | 0    | 0    |
| 2    | B   | 2,196.9 ns  | 21.05 ns  | 25.85 ns | 0.06  | 26.69 KB           | 6.5346   | 0    | 0    |
| 3    | A   | 39,317.8 ns | 489.25 ns | 457.65 ns| 1.00  | 584.38 KB          | 142.8223 | 0    | 0    |

### 1000 lines
| Rank | Way| Time (Mean) | Error        |StdDev     | Ratio |Memory(Allocated)| Gen0  | Gen1  | Gen2    
|------|----|------------- |-------      |--------   |-------|-------------   |------  |------  |------  |
| 1    | C | 92,619.0 ns    | 443.01 ns  |414.39 ns  | 0.02  | 239.17 KB      |36.9873 | 36.9873| 36.9873|
| 2    | B | 92,862.0 ns    | 1,153.03 ns|1,022.13 ns| 0.02  | 239.17 KB      | 36.9873| 36.9873   | 36.9873|
| 3    | A | 5,405,711.2 ns |36,014.56 ns|33,688.04 ns|1.00 | 57,705.05 KB    |15804.6875| 9898.4375 | 8898.4375|


### Winners
| Lines | Fastest | Least memory | Least GC |
|-------|---------|--------------|----------|
| 10    |  B      |    B&C       |    B&C   |
| 100   |  C      |    B&C       |    B&C   |
| 1000  |  C      |    B&C       |    B&C   |


1-With 1000 lines, which way is the fastest, and how many times faster than A?
= c is fastest, faster by 58.4 times

2-Which way uses the most memory and gives the GC the most work? Why?
= its the string because its immutable which means we cant modify it directly, it creates new instance instead of 
actually adding lines to the same string object

3-What is the difference between B and C? Why?
= usual StringBuilder starts with small space and double with each new added values, while the StringBuilder with capacity takes the value of space before adding the values so no its less work, and each value when appended already takes its pre-assigned location, they are basically the same underneath, but the stringBuilder with capacity can be quicker than the stringBuilder with no capacity, because we pre-allocated the capacity needed before hand.

4-Which way will you use in task 09?
= i used the stringbuilder with no capacity.