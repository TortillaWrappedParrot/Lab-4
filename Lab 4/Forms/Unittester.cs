using Lab_4.Objects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab_4.Forms
{
    /// <summary>
    /// Main code for Unittester functionality
    /// </summary>
    public partial class Unittester : Form
    {
        /// <summary>
        /// Form constructor
        /// </summary>
        public Unittester()
        {
            InitializeComponent();

            //Make sure the client class gets the movies saved
            movies = databaseManager.requestMovies();
        }

        /// <value>Property <c>databaseManager</c> represents the connection to the DatabaseManager functions</value>
        private DatabaseManager databaseManager = new DatabaseManager();
        /// <value>Property <c>dataset</c> represents the currently active set of users</value>
        private List<User>? dataset;
        /// <value>Property <c>databaseManager</c> represents the local storage of movies to prevent requesting multiple times</value>
        private List<Movie>? movies;

        //Test Fields
        /// <value>Property <c>databaseManager</c> represents the username that should be validated against</value>
        string targetLoginUser = "basicUser";
        /// <value>Property <c>databaseManager</c> represents the password of the account to determine success</value>
        string targetLoginPassword = "password1";


        /// <summary>
        /// The test start button on the form which validates and runs the specified amount of tests
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void button1_Click(object sender, EventArgs e)
        {
            if (movies == null)
            {
                movies = databaseManager.requestMovies();
            }

            //Storage variable
            int result;

            //Attempt parse and output it to the result
            if (int.TryParse(testAmountInput.Text, out result) && result > 0)
            {
                //Hide error if it was visible
                unittestError.Visible = false;

                //Create the set of users to use
                int amount = Random.Shared.Next(1, result + 100);
                int bookAmount = Random.Shared.Next(1, 50); //1 to 50 to ensure shorter test times as long 

                //This checks that the user creation is working
                dataset = databaseManager.createDummieAndReturn(amount, bookAmount, 12);
                
                //Check count as no users would be non-helpful for testing
                if (dataset.Count <= 0 || dataset == null || movies == null)
                {
                    unittestError.Visible = true;
                    unittestError.ForeColor = Color.Crimson;
                    unittestError.Text = "No generated users";
                } else
                {
                    //Show feedback that it has started
                    unittestError.Visible = true;
                    unittestError.ForeColor = Color.Green;
                    unittestError.Text = "Created Users";

                    //Shwo the progressbar and update the max to provide active feedback
                    progressBar1.Visible = true;
                    progressBar1.Maximum = result - 1;

                    //Progress Object allows UI updates during a loop as specifically the updating is tied to something else?
                    Progress<int> progress = new Progress<int>(percent =>
                    {
                        progressBar1.Value = percent;
                    });

                    //Run async to not yield the rest of the program, something I forgot to do for other functions
                    List<string> values = await Task.Run(() => runTests(result, progress));

                    //Insert at start to create a full list
                    values.Insert(0, $"Users Unable to be Created: {amount - dataset.Count}");
                    values.Insert(0, $"Users Created: {dataset.Count}");

                    //Update datasource
                    listBox1.DataSource = values;
                }
            } else
            {
                //Invalid number
                unittestError.Visible = true;
                unittestError.ForeColor = Color.Crimson;
                unittestError.Text = "Invalid number or non-positive value";
            }
        }

        /// <summary>
        /// The main unit testing function that tests both invalid and valid
        /// </summary>
        /// <param name="amount">The amount of tests</param>
        /// <param name="progress">The Progress object to report current status</param>
        /// <returns>string list with results</returns>
        private List<string> runTests(int amount, IProgress<int> progress)
        {
            //Counters for each type of success
            int validPassed = 0;
            int invalidPassed = 0;
            int failed = 0;


            for (int i = 0; i < amount; i++)
            {
                //Report back to Progress class to update UI, as for loops yield UI
                progress.Report(i);

                //Main test cases (0-1) are valid and (2-3) are invalid
                switch (Random.Shared.Next(0, 5))
                {
                    //Valid cases

                    //Search Function
                    case 0:
                        //Pick a random movie
                        Movie selected = movies[Random.Shared.Next(movies.Count)];

                        //Create an empty query
                        Filter? searchQuery = new Filter("", "", "", "", "");

                        //Create a random query based on one field to check
                        switch(Random.Shared.Next(0, 4))
                        {
                            //Description
                            case 0:
                                searchQuery = new Filter(selected.description, "", "", "", "");
                                break;

                            //Title
                            case 1:
                                searchQuery = new Filter("", selected.title, "", "", "");
                                break;

                            //Director
                            case 2:
                                searchQuery = new Filter("", "", selected.director, "", "");
                                break;

                            //Release Year
                            case 3:
                                searchQuery = new Filter("", "", "", selected.dateReleased.ToString(), "");
                                break;

                            //Genre
                            case 4:
                                searchQuery = new Filter("", "", "", "", selected.listedIn);
                                break;
                        }

                        //Search for movies meeting criteria
                        List<Movie> gottenMovies = Client.displayMovies(searchQuery);

                        //Check if the title is contained in the list showing we found what we wanted
                        if (gottenMovies.Any(m => m.title == selected.title))
                        {
                            validPassed++;
                        } else
                        {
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
                            //Split the string
                            string movieID = movie.Split("&")[0];
                            Movie? movieObj = movies.Find(m => m.movieID == movieID);

                            //Check if its null
                            if (movieObj != null)
                            {
                                //Update the dictionary for each member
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
                            //If any of the movies dont contain a top 8 cast member then the recomendation has failed
                            if (!topCast.Any(c => curMovie.castMembers.Contains(c)))
                            {
                                passed = false;
                                break;
                            }
                        }

                        //Check status
                        if (passed)
                        {
                            validPassed++;
                        } else
                        {
                            failed++;
                        }

                        break;

                    //Invalid Search
                    case 2:
                        //Pick two random movies for contradiction
                        Movie invalidSelection1 = movies[Random.Shared.Next(movies.Count)];
                        Movie invalidSelection2 = movies[Random.Shared.Next(movies.Count)];

                        //Make sure they are two seperate movies to prevent creating a valid query
                        while (invalidSelection2.title == invalidSelection1.title)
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
                                //This also tests an exception as the its not a date that can be parsed
                                invalidQuery = new Filter(invalidSelection2.title, invalidSelection1.listedIn, "", invalidSelection2.director, "");
                                break;

                            case 1:
                                //Leave query blank
                                break;

                            //Null case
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

                    //Invalid recomendation
                    case 3:
                        //Get random user
                        User? invalidUser = dataset[Random.Shared.Next(0, dataset.Count - 1)];

                        switch(Random.Shared.Next(0, 3))
                        {
                            //Empty watch history
                            case 0:
                                invalidUser.watchedMovies = "";
                                break;

                            //Malformed movie watch list
                            case 1:
                                invalidUser.watchedMovies = Guid.NewGuid().ToString();
                                break;

                            //Null user
                            case 2:
                                invalidUser = null;
                                break;
                        }

                        //Get the recomandations list
                        List<Movie> emptyRecomendations = Client.getRecomendations(invalidUser);

                        //If its greater than 0 then that means it didnt return an empty list which is an error
                        if (emptyRecomendations.Count <= 0)
                        {
                            invalidPassed++;
                        }
                        else
                        {
                            failed++;
                        }

                        break;

                    //Login test
                    case 4:
                        //Generate a password with a random ending
                        string inputPassword = "password" + Random.Shared.Next(0, 9);

                        //Attempt login
                        User? loggedUser = databaseManager.serverLogin(targetLoginUser, inputPassword);

                        //If its not logged in but correct password its a fail
                        if (loggedUser == null && inputPassword == targetLoginPassword)
                        {
                            failed++;
                        //If its logs in and the password matches then it passes
                        } else if (loggedUser != null && loggedUser.requestPassword() == targetLoginPassword)
                        {
                            validPassed++;
                        //If its logged in and the password doesnt match its a fail
                        } else if (loggedUser != null && loggedUser.requestPassword() != targetLoginPassword)
                        {
                            failed++;
                        //If nothing else matches then its a pass but invalid
                        } else
                        {
                            invalidPassed++;
                        }

                        break;
                }
            }

            //Return string list to allow assigning data source to listbox
            List<string> returnList = [
                $"Valid Passed: {validPassed}, %{(double)validPassed / amount * 100:F2}",
                $"Invalid Passed: {invalidPassed}, %{(double)invalidPassed / amount * 100:F2}",
                $"Failed: {failed}, %{(double)failed / amount * 100:F2}",
                ];

            return returnList;
        }
    }
}
