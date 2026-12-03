using Lab_4.Objects;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Lab_4
{
    /// <summary>
    /// The bridge between the database and the client.
    /// </summary>
    internal class DatabaseManager
    {
        /// <value>Property <c>endpointAPI</c> represents connection the external API that manages the CSV files</value>
        static private MockEndpoint endpointAPI = new MockEndpoint();

        /// <summary>
        /// Invokes the server for all movies from the CSV file
        /// </summary>
        /// <returns>Movie list</returns>
        public List<Movie> requestMovies()
        {
            return endpointAPI.getMovies();
        }

        /// <summary>
        /// Passes the credentials to the server and returns the provided User object if they were valid or null if they were not
        /// </summary>
        /// <param name="username">username to validate</param>
        /// <param name="password">password to validate</param>
        /// <returns></returns>
        public User? serverLogin(string username, string password)
        {
            return endpointAPI.validateLogin(username, password);
        }

        /// <summary>
        /// Updates the specified User's id with the new watchHistory
        /// </summary>
        /// <param name="id">The User id</param>
        /// <param name="watchHistory">The new watch history</param>
        /// <returns>True if it succeeds and false if it fails</returns>
        public bool updateUser(int id, string watchHistory)
        {
            return endpointAPI.updateUserMovies(id, watchHistory);
        }

        /// <summary>
        /// Attempts to create a new user with the specified details.
        /// </summary>
        /// <param name="username">The new username</param>
        /// <param name="password">The new password</param>
        /// <param name="watchHistory">The new watch history</param>
        /// <returns>True if it succeeds and false if it fails</returns>
        public bool createUser(string username, string password, string watchHistory)
        {
            return endpointAPI.addUser(username, password, watchHistory);
        }

        /// <value>Property <c>trendFiles</c> the different target trend values wanted</value>
        private string[] trendFields = ["Genre", "Title", "CastMember", "Director"];
        /// <value>Property <c>trendProperties</c> represents the object field counterpart to the values</value>
        private string[] trendProperties = ["listedIn", "title", "castMembers", "director"];

        /// <summary>
        /// Returns 10 fields of trend data based on User's watch history after the given date. This is done with duplicates and a for loop that gets all pairs from
        /// 4 fields which is 6 total pairs. The most popular of each category are also returned.
        /// </summary>
        /// <param name="goalDate">The oldest date that should be considered</param>
        /// <returns>A dictonary contaning relevant trend data.</returns>
        /// 
        /// <remarks>
        /// This function takes a while to work during practice and im not sure if it can be improved as a single loop through a movie takes about 10ms,
        /// however with each user having 10 movies thats 100ms per user meaning 10 users is a whole second. I would love to know if there was a better way around this
        /// but I feel like this is a limitation that I do not know how to go past.
        /// </remarks>
        public Dictionary<string, string> getUserTrends(DateOnly goalDate, List<User>? inputUsers)
        {
            //the table to be returned containg a string value to be used in a listbox
            Dictionary<string, string> returntable = new()
            {
                ["trending genre"] = "",
                ["trending movie"] = "",
                ["trending cast member"] = "",
                ["trending director"] = "",
                ["genre + title"] = "",
                ["genre + castmember"] = "",
                ["genre + director"] = "",
                ["title + castmember"] = "",
                ["title + director"] = "",
                ["castmember + director"] = ""
            };
            //a list of all users from the csv file
            List<User> userlist;

            if (inputUsers == null)
            {
                userlist = endpointAPI.getUsers();
            }
            else
            {
                userlist = inputUsers;
            }

            //a dictionary with a list to store duplicates and count them afterwards
            Dictionary<string, List<string>> trendcount = new()
            {
                ["trending genre"] = [],
                ["trending movie"] = [],
                ["trending cast member"] = [],
                ["trending director"] = [],
                ["genre + title"] = [],
                ["genre + castmember"] = [],
                ["genre + director"] = [],
                ["title + castmember"] = [],
                ["title + director"] = [],
                ["castmember + director"] = []
            };

            //loop through each user
            foreach (User user in userlist)
            {
                //get all watched movies
                string[] watchhistory = user.getWatchedMovies().Split("|");

                foreach (string movie in watchhistory)
                {
                    //split into id and watch date
                    string movieid = movie.Split("&")[0];
                    string watchdate = movie.Split("&")[1];

                    Movie? targetmovie = endpointAPI.getMovie(movieid); //get movie from api as no local copy
                    DateOnly moviedate; //create variable for out

                    //attempt parse
                    bool moviedatecheck = DateOnly.TryParseExact(watchdate, "yyyy-mm-dd", out moviedate);

                    //if it fails go to next
                    if (moviedatecheck == false)
                    {
                        continue;
                    }

                    //check if it is not null and is recent enough
                    if (targetmovie != null && moviedate >= goalDate)
                    {
                        //store genres for most trending
                        string[] listedgenres = targetmovie.listedIn.Split(", ");

                        foreach (string genre in listedgenres)
                        {
                            //check for empty genres (dont believe there are but some weird edge cases have occured)
                            if (!genre.Trim().IsWhiteSpace())
                            {
                                trendcount["trending genre"].Add(genre);
                            }
                        }

                        //store titles for most trending
                        trendcount["trending movie"].Add(targetmovie.title);

                        //store cast for most trending
                        string[] listedcast = targetmovie.castMembers.Split(", ");

                        foreach (string castmember in listedcast)
                        {
                            //check for empty cast sets
                            if (!castmember.Trim().IsWhiteSpace())
                            {
                                trendcount["trending cast member"].Add(castmember);
                            }
                        }

                        //store directors for most trending and check for empty sets
                        if (!targetmovie.director.Trim().IsWhiteSpace())
                        {
                            trendcount["trending director"].Add(targetmovie.director);
                        }

                        //loops 6 times to get all needed trend data
                        //a -> b
                        //a -> c
                        //a -> d
                        //b -> c
                        //b -> d
                        //c -> d
                        for (int i = 0; i < 3; i++)
                        {
                            //get value using getproperty() so that a string can be inputted and trendproperties to prevent hard coding
                            string firstvalue = (string)targetmovie.GetType().GetProperty(trendProperties[i]).GetValue(targetmovie, null);

                            //offset prevents hitting the same field for both
                            for (int j = i + 1; j < 4; j++)
                            {
                                //get second value with the same way
                                string secondvalue = (string)targetmovie.GetType().GetProperty(trendProperties[j]).GetValue(targetmovie, null);

                                //check for empty values beforehand
                                if (firstvalue.Trim().IsWhiteSpace() || secondvalue.Trim().IsWhiteSpace())
                                {
                                    continue;
                                }

                                //checks for cast members and genres as they have multiple values

                                //firstvalue is a set and secondvalue is not a set
                                if (firstvalue.Split(", ").Length > 1 && secondvalue.Split(", ").Length <= 1)
                                {
                                    string[] splitfirst = firstvalue.Split(", ");

                                    foreach (string splitfirstvalue in splitfirst)
                                    {
                                        //append all first values to secondvalue
                                        trendcount[trendFields[i] + " + " + trendFields[j]].Add(splitfirstvalue + " & " + secondvalue);
                                    }

                                    //continue to prevent wasted processing
                                    continue;
                                }

                                //firstvalue is not a set and secondvalue is a set
                                if (firstvalue.Split(", ").Length <= 1 && secondvalue.Split(", ").Length > 1)
                                {
                                    string[] splitsecond = secondvalue.Split(", ");

                                    foreach (string splitsecondvalue in splitsecond)
                                    {
                                        //append all second values to firstvalue
                                        trendcount[trendFields[i] + " + " + trendFields[j]].Add(firstvalue + " & " + splitsecondvalue);
                                    }

                                    continue;
                                }

                                //both values are a set
                                if (firstvalue.Split(", ").Length > 1 && secondvalue.Split(", ").Length > 1)
                                {
                                    string[] splitfirst = firstvalue.Split(", ");
                                    string[] splitsecond = secondvalue.Split(", ");

                                    foreach (string splitfirstvalue in splitfirst)
                                    {
                                        foreach (string splitsecondvalue in splitsecond)
                                        {
                                            //append to each other to cover all possible combinations
                                            trendcount[trendFields[i] + " + " + trendFields[j]].Add(splitfirstvalue + " & " + splitsecondvalue);
                                        }
                                    }

                                    continue;
                                }

                                //neither values are a set
                                if (firstvalue.Split(", ").Length <= 1 && secondvalue.Split(", ").Length <= 1)
                                {
                                    //append base values
                                    trendcount[trendFields[i] + " + " + trendFields[j]].Add(firstvalue + " & " + secondvalue);
                                }
                            }
                        }
                    }
                }
            }

            //loop through dictionary with keyvaluepair to duplicate it and to get most trending data
            foreach (KeyValuePair<string, List<string>> entry in trendcount)
            {
                returntable[entry.Key] = entry.Value.GroupBy(x => x) //groups values into one
                          .OrderByDescending(x => x.Count()).Select(x => x.Key).FirstOrDefault(); //orders by count, then select based off the key name then return first which returns the top result
            }

            //after assignment the table is filled
            return returntable;
        }

        /// <summary>
        /// Creates dummy users and adds it to the csv file
        /// </summary>
        /// <param name="userAmountNum">The amount of users to create</param>
        /// <param name="movieAmountNum">The amount of movies for each</param>
        /// <param name="oldestYearNum">The oldest year they could've watched movies</param>
        /// <returns></returns>
        public bool createDummies(int userAmountNum, int movieAmountNum, int oldestYearNum)
        {
            if (userAmountNum <= 0 || movieAmountNum <= 0 || oldestYearNum < 0 || oldestYearNum > DateTime.Now.Year * 12)
            {
                return false;
            }

            //Get a copy of all Movie
            List<Movie> movieList = requestMovies();

            //Get the min by subtracting the current by the month to get a past date
            DateOnly dayNumberMin = DateOnly.FromDateTime(DateTime.Now).AddMonths(-(oldestYearNum));
            DateOnly dayNumberMax = DateOnly.FromDateTime(DateTime.Now);

            //Loop through specified amount
            for (int i = 0; i < userAmountNum; i++)
            {
                //StringBuilder as appending will be faster
                StringBuilder sb = new StringBuilder();

                //Special linq query to get random movies that are unique
                //First all duplicates are removed, then it is ordered by a Random value to "shuffle" the list
                //Then it takes the amount of movies specified off the top before being converted to a list
                List<Movie> chosenMovies = movieList.Distinct().OrderBy(_ => Random.Shared.Next()).Take(movieAmountNum).ToList();

                //Loop through each movie
                foreach (Movie movie in chosenMovies)
                {
                    //Check if the min date is lower than the movie, cant see a movie thats not out
                    if (movie.getDate() != null && movie.getDate() > dayNumberMin)
                    {
                        //This is showing an warning but even when I used movie != null, it still appeared making me think it something else
                        DateOnly dateCheck = (DateOnly)movie.getDate();

                        //Get a random day number betweene the min and max
                        DateOnly selectedDate = DateOnly.FromDayNumber(Random.Shared.Next(dateCheck.DayNumber, dayNumberMax.DayNumber + 1));

                        //Convert it into the standard string format "s1&2026-11-20"
                        sb.Append(movie.movieID + "&" + selectedDate.ToString("yyyy-MM-dd"));
                    }
                    else
                    {
                        //If its not lower then proceed as normal
                        DateOnly selectedDate = DateOnly.FromDayNumber(Random.Shared.Next(dayNumberMin.DayNumber, dayNumberMax.DayNumber + 1));
                        sb.Append(movie.movieID + "&" + selectedDate.ToString("yyyy-MM-dd"));
                    }

                    //Append divider at end
                    sb.Append('|');
                }

                //Remove last divider to clean up
                sb.Remove(sb.Length - 1, 1);

                //Check if the user is created succesfully using a Guid to drastiaclly reduce chance of duplicates
                bool check = createUser(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), sb.ToString());

                //If its fails then cancel the operation
                if (check == false)
                {
                    return false;
                }
            }

            //Else return true
            return true;
        }

        public List<User> createDummieAndReturn(int userAmountNum, int movieAmountNum, int oldestYearNum)
        {
            List<User> returnList = new List<User>();

            if (userAmountNum <= 0 || movieAmountNum <= 0 || oldestYearNum < 0 || oldestYearNum > DateTime.Now.Year * 12)
            {
                //Return empty to show that it failed validation
                return returnList;
            }

            //Get a copy of all Movie
            List<Movie> movieList = requestMovies();

            //Get the min by subtracting the current by the month to get a past date
            DateOnly dayNumberMin = DateOnly.FromDateTime(DateTime.Now).AddMonths(-(oldestYearNum));
            DateOnly dayNumberMax = DateOnly.FromDateTime(DateTime.Now);

            //Loop through specified amount
            for (int i = 0; i < userAmountNum; i++)
            {
                //StringBuilder as appending will be faster
                StringBuilder sb = new StringBuilder();

                //Get random movielist
                List<Movie> chosenMovies = movieList.Distinct().OrderBy(_ => Random.Shared.Next()).Take(movieAmountNum).ToList();

                //Loop through each movie
                foreach (Movie movie in chosenMovies)
                {
                    //Check if the min date is lower than the movie, cant see a movie thats not out
                    if (movie.getDate() != null && movie.getDate() > dayNumberMin)
                    {
                        //This is showing an warning but even when I used movie != null, it still appeared making me think it something else
                        DateOnly dateCheck = (DateOnly)movie.getDate();

                        //Get a random day number betweene the min and max
                        DateOnly selectedDate = DateOnly.FromDayNumber(Random.Shared.Next(dateCheck.DayNumber, dayNumberMax.DayNumber + 1));

                        //Convert it into the standard string format "s1&2026-11-20"
                        sb.Append(movie.movieID + "&" + selectedDate.ToString("yyyy-MM-dd"));
                    }
                    else
                    {
                        //If its not lower then proceed as normal
                        DateOnly selectedDate = DateOnly.FromDayNumber(Random.Shared.Next(dayNumberMin.DayNumber, dayNumberMax.DayNumber + 1));
                        sb.Append(movie.movieID + "&" + selectedDate.ToString("yyyy-MM-dd"));
                    }

                    //Append divider at end
                    sb.Append('|');
                }

                //Remove last divider to clean up
                sb.Remove(sb.Length - 1, 1);

                //Check if the user is created succesfully using a Guid to drastiaclly reduce chance of duplicates
                User newUser = new User(i, Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), DateOnly.FromDateTime(DateTime.Now), sb.ToString(), false);

                //Add to return list
                if (newUser != null)
                {
                    returnList.Add(newUser);
                }
            }

            //Return list
            return returnList;
        }
    }
}
