//*****************************************************************************
//** 3461. Check If Digits Are Equal in String After Operations I   leetcode **
//*****************************************************************************
//** Digits dance and fuse in line,                                          **
//** Each pair reduced by mod divine,                                        **
//** Till two remain, a mirrored view,                                       **
//** If twins they stand, the test is true.                                  **
//*****************************************************************************
//** The top code is mine, which does not work, like me, and the bottom code **
//** is ChatGPT, which produced working code out of mine.  Maybe ChatGPT can **
//** help me get a jorb?                                                     **
//*****************************************************************************

/*
bool hasSameDigits(char* s) {
    int len = strlen(s);
    char hashbrown[101] = {0};
    for(int i = 0; i < len - 1; i++)
    {
        for(int j = 0; j <= len - 1 - i; j++)
        {
//            printf("first = %d , second = %d\n",s[j],s[j+1]);
            int one = s[j] - '0';
            int two = s[j + 1] - '0';
            hashbrown[j] = (((one + two) % 10) + '0');
        }
        hashbrown[len - 1] = '\0';
        strcpy(s,hashbrown);
        len--;
    }
    return s[0] == s[1];
}
*/

bool hasSameDigits(char* s)
{
    int len = strlen(s);
    char next[101];

    while (len > 2)
    {
        for (int i = 0; i < len - 1; i++)
            next[i] = ((s[i] - '0' + s[i + 1] - '0') % 10) + '0';

        next[len - 1] = '\0';
        strcpy(s, next);
        len--; 
    }

    return s[0] == s[1];
}