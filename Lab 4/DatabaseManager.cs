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

        /// <value>Property <c>categories</c> lists each category to be stored</value>
        string[] categories =
            [
                "Trending Movie", "Trending Genre", "Trending Cast Member", "Trending Director",
                "Genre + Title", "Genre + CastMember", "Genre + Director",
                "Title + CastMember", "Title + Director", "CastMember + Director"
            ];
        /// <value>Property <c>trendFields</c> lists each category for pairwise</value>
        private string[] trendFields = ["Genre", "Title", "CastMember", "Director"];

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
            //Store movie in a double dictonary instead of large list of duplicates as incrementing is faster than adding then reading
            Dictionary<string, Dictionary<string, int>> trendCounts = categories.ToDictionary(
                c => c,
                _ => new Dictionary<string, int>()
            );

            //Check for input users else get all users
            List<User> userList = inputUsers ?? endpointAPI.getUsers();

            //Store movies locally to prevent re-fetching movies
            Dictionary<string, Movie?> movieCache = new();

            //Loop through each user
            foreach (User user in userList)
            {
                //Get the raw string
                string watchedRaw = user.getWatchedMovies();

                //Check if its empty
                if (string.IsNullOrWhiteSpace(watchedRaw))
                {
                    continue;
                }

                //Loop through each movie based off first delimiter
                foreach (string movieEntry in watchedRaw.Split('|'))
                {
                    //Split into id and watch time then check if there are 2 parts in case of malformed
                    string[] parts = movieEntry.Split('&');
                    if (parts.Length < 2)
                    {
                        continue;
                    }

                    //Check the date and compare in same line to prevent fetching out of date movies
                    if (!DateOnly.TryParseExact(parts[1], "yyyy-MM-dd", out DateOnly movieDate) || movieDate < goalDate)
                    {
                        continue;
                    }

                    //Attempt to get movie from cache else fetch it and add to cache
                    string movieID = parts[0];
                    if (!movieCache.TryGetValue(movieID, out Movie? targetMovie))
                    {
                        targetMovie = endpointAPI.getMovie(movieID);
                        movieCache[movieID] = targetMovie;
                    }

                    //Check if movie is null
                    if (targetMovie == null)
                    {
                        continue;
                    }

                    //Turning all fields into an array allows for a 2D array of elements allowing pairwise combinations to beformed faster
                    //Split functions have split options to trim everything before hand (this is something I didn't know the first time)
                    string[] genres = targetMovie.listedIn.Split(", ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    string[] cast = targetMovie.castMembers.Split(", ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    string[] directors = targetMovie.director.Split(", ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                    //Director can be null so check and return an empty array as it will error due to out of bounds later if not
                    string[] titles = string.IsNullOrWhiteSpace(targetMovie.title) ? [] : [targetMovie.title.Trim()];

                    // Count single trends and increment their key
                    foreach (string genre in genres)
                    {
                        trendCounts["Trending Genre"][genre] = trendCounts["Trending Genre"].GetValueOrDefault(genre) + 1;
                    }

                    //Loop through array as if it has no elements titles[0] will be out of bounds normally and a foreach loop will skip if its empty
                    foreach (string title in titles)
                    {
                        trendCounts["Trending Movie"][title] = trendCounts["Trending Movie"].GetValueOrDefault(title) + 1;
                    }
                    

                    foreach (string member in cast)
                    {
                        trendCounts["Trending Cast Member"][member] = trendCounts["Trending Cast Member"].GetValueOrDefault(member) + 1;
                    }

                    foreach (string director in directors)
                    {
                        trendCounts["Trending Director"][director] = trendCounts["Trending Director"].GetValueOrDefault(director) + 1;
                    }
                    

                    //Pairwise 2d array
                    string[][] fieldValues = [genres, titles, cast, directors];

                    //Repeat 6 times for all cominations
                    for (int i = 0; i < 3; i++)
                    {
                        //Check for empty director or cast
                        if (fieldValues[i].Length == 0) continue;

                        for (int j = i + 1; j < 4; j++)
                        {
                            if (fieldValues[j].Length == 0) continue;

                            //Get the dictionary
                            Dictionary<string, int> targetDict = trendCounts[$"{trendFields[i]} + {trendFields[j]}"];

                            //Loop through each field instead of splitting 4 times like in the previous iteration
                            foreach (string val1 in fieldValues[i])
                            {
                                foreach (string val2 in fieldValues[j])
                                {
                                   //Increment
                                   targetDict[$"{val1} & {val2}"] = targetDict.GetValueOrDefault($"{val1} & {val2}") + 1;
                                }
                            }
                        }
                    }
                }
            }

            Dictionary<string, string> returnTable = new();
            foreach (string category in categories)
            {
                //Assign return table to the highest value in each category, similar to how it functioned in last but no groupby as its incremental instead
                returnTable[category] = trendCounts[category].Count > 0 ? trendCounts[category].MaxBy(x => x.Value).Key : "";
            }

            //Return dictonary
            return returnTable;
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
