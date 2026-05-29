using LikhoAi_2;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LikhoAi_2
{//start ofnamespace
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {//start of class

        //creating an instance for the class Array
        ArrayList reply = new ArrayList();
        ArrayList ignore = new ArrayList();
        user_name check_name = new user_name();

        // variables
        string username = string.Empty;
        string pre_question = string.Empty;
        int counting = 0;

        public MainWindow()
        {//constructor
            InitializeComponent();

            new respond(reply, ignore) { };

            //creating an instance for the class voice_greeting 
            //with an object name greet
            voice_greeting greet = new voice_greeting();

            //call the voice method
            greet.greet();

        }//end of constructor

        private void proceed(object sender, RoutedEventArgs e)
        {//event handler for the proceed button
         //this will hide the username input and show the chat interface

            //Hide home page grid and set Username grid visible
            home_grid.Visibility = Visibility.Hidden;
            username_grid.Visibility = Visibility.Visible;



        }//end of event handler

        private void submit_username(object sender, RoutedEventArgs e)
        {//event handler for the submit username button
         //this will save the username and proceed to the chat interface

            // get username from textbox
            string enteredUsername = usernames_input.Text.Trim();

            // check if username is empty
            if (string.IsNullOrWhiteSpace(enteredUsername))
            {
                MessageBox.Show("Enter username", "Username Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            //check the user name from memory recall
            username = check_name.submit_name(usernames_input, chats);

            //Hide username page grid and set chats grid visible
            username_grid.Visibility = Visibility.Hidden;
            chat_grid.Visibility = Visibility.Visible;


            //Hide username page grid and set chats grid visible
            username_grid.Visibility = Visibility.Hidden;
            chat_grid.Visibility = Visibility.Visible;



        }//end of event handler

        private void send(object sender, RoutedEventArgs e)
        {//event handler for the send button

            // Get the question from the design and sanitize it
            string rawQuestion = question.Text.ToString().Trim();

            if (string.IsNullOrWhiteSpace(rawQuestion))
            {
                error_method("LikhoAi", "Please enter a question.");
                return;
            }

            // Remove special characters and clean the question
            string questions = RemoveSpecialCharacters(rawQuestion);

            // Show what the user typed 
            error_method(username, rawQuestion);


            //ai chats and auto_show_interest
            auto_show_interest();
            ai_check(questions);




        }//end of event handler

        private void ai_check(string questions)
        {
            throw new NotImplementedException();
        }

        private void auto_show_interest()
        {
            throw new NotImplementedException();
        }

        private string RemoveSpecialCharacters(string rawQuestion)
        {
            throw new NotImplementedException();
        }

        private void error_method(string v1, string v2)
        {
            throw new NotImplementedException();
        }
    }//end of class
}//end of namespace

