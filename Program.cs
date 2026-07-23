//*****************************************************************************
//** 3513. Number of Unique XOR Triplets I                          leetcode **
//*****************************************************************************

int uniqueXorTriplets(int* nums, int numsSize)
{
    int limit;
    
    (void)nums;
    
    if (numsSize <= 2)
    {
        return numsSize;
    }
    
    limit = 1;
    
    while (limit <= numsSize)
    {
        limit <<= 1;
    }
    
    return limit;
}