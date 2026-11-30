using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET_2007_ASSIGNMENT
{
   public class LoginSortManager
   {
        
        
            public List<LoginAttempt> SortByTimestamp(List<LoginAttempt> attempts)

            {
                List<LoginAttempt> SortedAttempts = new List<LoginAttempt>(attempts);
                for (int i = 0; i < SortedAttempts.Count - 1; i++)
                {
                    for (int j = 0; j < SortedAttempts.Count - i - 1; j++)
                    {
                        if (SortedAttempts[j].Timestamp > SortedAttempts[j + 1].Timestamp)
                        {
                            LoginAttempt temp = SortedAttempts[j];
                            SortedAttempts[j] = SortedAttempts[j + 1];
                            SortedAttempts[j + 1] = temp;
                        }
                    }
                }
                return SortedAttempts;
            }

        public List<LoginAttempt> SortByUsername(List<LoginAttempt> attempts)

        {
            List<LoginAttempt> sortedAttempts = new List<LoginAttempt>(attempts);
            for (int i = 0; i < sortedAttempts.Count - 1; i++)
            {
                for (int j = 0; j < sortedAttempts.Count - i - 1; j++)
                {
                   if( string.Compare(sortedAttempts[j].Username, sortedAttempts[j + 1].Username)> 0)
                   {
                        LoginAttempt temp = sortedAttempts[j];
                        sortedAttempts[j] = sortedAttempts[j + 1];
                        sortedAttempts[j + 1] = temp;
                   }
                }
            }
            return sortedAttempts;
        }
        public List<LoginAttempt> SortByFailedAttempts(List<LoginAttempt> attempts)
        {
            Dictionary<string, int> failedAttempts = new Dictionary<string, int>();
            foreach(LoginAttempt attempt in attempts)
            {
                if (!failedAttempts.ContainsKey(attempt.Username))
                {

                    failedAttempts.Add(attempt.Username, 0);

                }
                if (attempt.IsSuccessful == false)
                {
                    failedAttempts[attempt.Username]++;
                }
               


            }

            List<LoginAttempt> sortedAttempts = new List<LoginAttempt>(attempts);
            for (int i = 0; i < sortedAttempts.Count - 1; i++)
            {
                for (int j = 0; j < sortedAttempts.Count - i - 1; j++)
                {
                    if (failedAttempts[sortedAttempts[j].Username]> failedAttempts[sortedAttempts[j+1].Username])
                    {
                        LoginAttempt temp = sortedAttempts[j];
                        sortedAttempts[j] = sortedAttempts[j + 1];
                        sortedAttempts[j + 1] = temp;
                    }
                }
            }
            return sortedAttempts;
        }
   }
}
