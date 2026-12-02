using Lab_4.Objects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab_4.Forms
{
    public partial class Unittester : Form
    {
        public Unittester()
        {
            InitializeComponent();

            movies = databaseManager.requestMovies();
        }

        private DatabaseManager databaseManager = new DatabaseManager();
        private List<User> dataset;
        private List<Movie> movies;



        private async void button1_Click(object sender, EventArgs e)
        {
            int result;

            if (int.TryParse(testAmountInput.Text, out result) && result > 0)
            {
                //Hide error if it was visible
                unittestError.Visible = false;

                //Create the set of users to use
                int amount = Random.Shared.Next(1, result + 100);
                int bookAmount = Random.Shared.Next(1, 30);

                //This checks that the user creation is working
                dataset = databaseManager.createDummieAndReturn(amount, bookAmount, 12);

                unittestError.Visible = true;
                unittestError.ForeColor = Color.Green;
                unittestError.Text = "Created Users";

                progressBar1.Visible = true;
                progressBar1.Maximum = result - 1;

                var progress = new Progress<int>(percent =>
                {
                    progressBar1.Value = percent;
                });

                List<string> values = await Task.Run(() => runTests(result, progress));
                values.Insert(0, $"Users Failed: {amount - dataset.Count}");
                values.Insert(0, $"Users Created: {dataset.Count}");

                listBox1.DataSource = values;
            } else
            {
                unittestError.Visible = true;
                unittestError.ForeColor = Color.Crimson;
                unittestError.Text = "Invalid number or non-positive value";
            }
        }

        List<string> categories = [
            "Valid Passed",
            "Invalid Passed",
            "Failed"
            ];

        private List<string> runTests(int amount, IProgress<int> progress)
        {
            int validPassed = 0;
            int invalidPassed = 0;
            int failed = 0;

            for (int i = 0; i < amount; i++)
            {
                progress.Report(i);
                switch (Random.Shared.Next(0, 4))
                {
                    //Valid cases

                    //Search Function
                    case 0:
                        //Pick a random movie
                        Movie selected = movies[Random.Shared.Next(movies.Count)];

                        //Create an empty query
                        Filter? searchQuery = new Filter("", "", "", "", "");

                        //Create a random query based on certain combined fields to show different combinations
                        switch(Random.Shared.Next(0, 4))
                        {
                            //Title + Director
                            case 0:
                                searchQuery = new Filter("", selected.title, selected.director, "", "");
                                break;

                            //Title + Date Released
                            case 1:
                                searchQuery = new Filter("", selected.title, "", selected.dateReleased.ToString(), "");
                                break;

                            //Title + Genres
                            case 2:
                                searchQuery = new Filter("", selected.title, "", "", selected.listedIn);
                                break;

                            //Title + Description
                            case 3:
                                searchQuery = new Filter(selected.description, selected.title, "", "", "");
                                break;
                        }

                        List<Movie> gottenMovies = Client.displayMovies(searchQuery);

                        //Check for the title as there are edge cases suchs as the show "Dogs" and a genre which has multiple results
                        if (gottenMovies.Any(m => m.title == selected.title))
                        {
                            validPassed++;
                        } else
                        {
                            Debug.Write("Failed Search");
                            failed++;
                        }

                        break;

                    //Client recomendation
                    case 1:
                        //Create a list for the members
                        Dictionary<string, int> watchedCast = new Dictionary<string, int>();

                        //Get random user
                        User selectedUser = dataset[Random.Shared.Next(0, dataset.Count - 1)];

                        //Save all cast members watched
                        foreach (string movie in selectedUser.getWatchedMovies().Split("|"))
                        {
                            string movieID = movie.Split("&")[0];
                            Movie? movieObj = movies.Find(m => m.movieID == movieID);

                            if (movieObj != null)
                            {
                                foreach(string member in movieObj.castMembers.Split(", "))
                                {
                                    watchedCast[member] = watchedCast.GetValueOrDefault(member) + 1;
                                }
                            }
                        }

                        //Get the top 8 cast members
                        List<string> topCast = watchedCast.OrderByDescending(kvp => kvp.Value).Take(8)
                                                            .Select(kvp => kvp.Key).ToList();

                        //Get the recomandations list
                        List<Movie> recomndations = Client.getRecomendations(selectedUser);

                        bool passed = true;

                        //Check if any do not have the cast members as that should be invalid
                        foreach (Movie curMovie in recomndations)
                        {
                            if (!topCast.Any(c => curMovie.castMembers.Contains(c)))
                            {
                                passed = false;
                                break;
                            }
                        }

                        if (passed)
                        {
                            validPassed++;
                        } else
                        {
                            Debug.Write("Failed Recomend");
                            failed++;
                        }

                        break;

                    //Invalid cases
                    case 2:
                        //Pick a random movie
                        Movie invalidSelection1 = movies[Random.Shared.Next(movies.Count)];
                        Movie invalidSelection2 = movies[Random.Shared.Next(movies.Count)];

                        while (invalidSelection2 == invalidSelection1)
                        {
                            invalidSelection2 = movies[Random.Shared.Next(movies.Count)];
                        }

                        //Create an empty query
                        Filter? invalidQuery = new Filter("", "", "", "", "");

                        //Create a random query based on certain combined fields, these fields combined ensure that there should only be one answer
                        switch (Random.Shared.Next(0, 3))
                        {
                            //Contradicting query
                            case 0:
                                invalidQuery = new Filter(invalidSelection2.title, invalidSelection1.listedIn, "", invalidSelection2.director, "");
                                break;

                            case 1:
                                //Leave query blank
                                break;

                            case 2:
                                invalidQuery = null;
                                break;
                        }

                        //Empty query returns whole list as filters are empty, returns none if they dont match
                        List<Movie> invalidList = Client.displayMovies(invalidQuery);

                        //Check for one of the two conditions
                        if (invalidList.Count == 0 || invalidList.Count == movies.Count)
                        {
                            invalidPassed++;
                        }
                        else
                        {
                            failed++;
                        }

                        break;

                    case 3:
                        User? invalidUser = dataset[Random.Shared.Next(0, dataset.Count - 1)];

                        switch(Random.Shared.Next(0, 2))
                        {
                            case 0:
                                invalidUser = dataset[Random.Shared.Next(0, dataset.Count - 1)];
                                invalidUser.watchedMovies = "";
                                break;

                            case 1:
                                invalidUser = null;
                                break;
                        }

                        //Get the recomandations list
                        List<Movie> emptyRecomendations = Client.getRecomendations(invalidUser);

                        if (emptyRecomendations.Count <= 0)
                        {
                            invalidPassed++;
                        }
                        else
                        {
                            failed++;
                        }

                        break;
                }
            }

            List<string> returnList = [
                $"Valid Passed: {validPassed}",
                $"Invalid Passed: {invalidPassed}",
                $"Failed: {failed}",
                ];

            return returnList;
        }
    }
}
