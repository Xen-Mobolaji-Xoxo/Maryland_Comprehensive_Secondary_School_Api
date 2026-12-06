namespace Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder
{
    public class Hi_De_Creator : IHi_De_Creator
    {
        public Guid Generator(long Current_Id, Guid Current_Guid)
        {
            //Condition to handle exceptions from parameters
            if (Current_Id > 9999999998999)
            {
                throw new ArgumentNullException(nameof(Current_Id), "Maximum Hi_De Generator value reached!(VALUE > 9,999,999,998,999)");
            }

            if (Current_Guid == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(Current_Guid), "Current_Guid cannot be null.");
            }

            if (Current_Id < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Current_Id), "Current_Id cannot be negative.");
            }
            //Coverting Guid to string without hyphens
            string CompleteGuid = Current_Guid.ToString("N");
            //Getting First ten guids and last 9 Guids
            string FirstTenGuids = CompleteGuid.Remove(10, 22);
            string LastNineGuids = CompleteGuid.Remove(0, 23);
            //Convertion of Current_Id to custom guid values process starts..
            //Adding 1000 to Current_Id
            Current_Id = Current_Id + 1000;
            //Converting Current_Id to string
            string Current_Id_ToString = Current_Id.ToString();
            //Converting Current_Id to char array
            //concatenating the number from the left by adding zeros till id.lenght is equal to 13.. so if id lenght is
            //equal to 13, then no extra zero would be added and if id.lenght is 12 or lower.. then extra zeros would be added
            while (Current_Id_ToString.Length < 13)
            {
                Current_Id_ToString = "0" + Current_Id_ToString;
            }
            //Converting Current_Id string value to char array and assigning it to a variable for future usage
            char[] Current_Id_Array = Current_Id_ToString.ToCharArray();
            //The GenerateRandomValue is assigned to a char array vaiable for future usage
            char[] FinalRandomValueChar = GenerateRandomValue(FirstTenGuids, LastNineGuids);
            //Below is the int used to icrease the array value for FinalRandomValueChar 
            int FRVC_Increament = 0;
            //Below is the string used to concatenate all the CustomGuidValues
            string Custom_Hi_De = "";
            //Below is the char array values that would be used to replace the Current_Id when its between
            //any number from 1-9
            char[] OneToNineAphabets = { '0', '1', '2', '4', '6', '8', 'A', 'C', 'E' };
            //Below is the foreach loop used to generate the custom_hi_de values
            foreach (char c in Current_Id_Array)
            {
                if (Convert.ToInt32(c.ToString()) == 0)
                {
                    Custom_Hi_De = Custom_Hi_De + FinalRandomValueChar[FRVC_Increament++];
                }
                else if (Convert.ToInt32(c.ToString()) > 0)
                {
                    Custom_Hi_De = Custom_Hi_De + OneToNineAphabets[Convert.ToInt32(c.ToString()) - 1];
                }
                else
                {
                    Custom_Hi_De = Custom_Hi_De + "";
                }
            }
            //The Advanced_Generator_Shuffler method shuffles the Generated Custom_Hi_De value and assigns
            //it to a string variable
            string Hi_De_Value = Advanced_G_Shuffler(FirstTenGuids + Custom_Hi_De + LastNineGuids);
            //The string Hi_De_Value is converted to a Guid value and then assigned to a guid variable
            Guid Hi_De_GuidValue = Guid.Parse(Hi_De_Value);
            //The Guid value is returned below
            return Hi_De_GuidValue;
        }
        public long Extractor(Guid Hi_De_Value)
        {
            //The guid value is converted to a string value and a format specifier is
            //used during the conversion to remove the hyphens
            string Hi_De_StrValue = Hi_De_Value.ToString("N");
            //The Advanced_Extractor_Shuffler method takes in the string value and re-shuffles it.
            //The returned string value is then assigned to a string variable
            string CompleteGuid = Advanced_E_Shuffler(Hi_De_StrValue);
            //Getting First ten guids and last 9 Guids
            string FirstTenGuids = CompleteGuid.Remove(10, 22);
            string LastNineGuids = CompleteGuid.Remove(0, 23);
            //Getting the mid Guid value
            string MidGuidValue = CompleteGuid.Remove(0, 10).Remove(13, 9);
            //The GenerateRandomValue is assigned to a char array vaiable for future usage
            char[] FinalRandomValueChar = GenerateRandomValue(FirstTenGuids, LastNineGuids);
            //The Final Random Value Char array is converted to string using the string constructor. It is further
            //assigned to a string variable for future usage
            string FinalRandomValueStr = new string(FinalRandomValueChar);
            //Below is the string used to concatenate all the extracted Current_Id values
            string Hi_De_Extractor = "";
            //Below is the char array for the Current_Id when its between any number from 1-9
            string[] OneToNineAphabetsStrArray = { "0", "1", "2", "4", "6", "8", "A", "C", "E" };
            //Below is the string variable for the numbers 1 to 9
            string OneToNine = "123456789";
            //The string variable for the numbers 1 to 9 is converted to char array and then assigned to
            //a char array variable for future usage
            char[] OneToNineChar = OneToNine.ToCharArray();
            //Below we convert the MidGuidValues to char arrays
            char[] MidGuidCharValues = MidGuidValue.ToCharArray();
            //We convert the MidGuidCharValues to string array using a string array variable and for loop
            string[] MidGuidStrArrayValues = new string[MidGuidCharValues.Length];
            for (int i = 0; i < MidGuidCharValues.Length; i++)
            {
                MidGuidStrArrayValues[i] = MidGuidCharValues[i].ToString();
            }
            //Below is the foreach loop used to extract the Generated Hi_De values
            long Current_Id_Value = 0;
            foreach (string c in MidGuidStrArrayValues)
            {
                if (FinalRandomValueStr.ToLower().Contains(c, StringComparison.OrdinalIgnoreCase))
                {
                    Hi_De_Extractor = Hi_De_Extractor + "0";
                }

                for (int i = 0; i < 9; i++)
                {
                    if (OneToNineAphabetsStrArray[i].ToLower().Contains(c.ToLower()))
                    {
                        Hi_De_Extractor = Hi_De_Extractor + OneToNineChar[i];
                        break; // exit the loop after finding the match
                    }
                }
            }
            //We Convert the Hi_De_Extractor to a long and then assign it to the Current_Id_Value
            Current_Id_Value = Convert.ToInt64(Hi_De_Extractor);
            //We subtract 1000 from the Current_Id value and return it
            return Current_Id_Value - 1000;
        }
        public char[] GenerateRandomValue(string FirstTenGuids, string LastNineGuids)
        {
            //creating condition to replace numbers in array with alphabets
            //This are the random values that would be substituted with any zero in our current_id value, So we have multiple 
            //random values because we would be determining the random char to use based on the first guid letter
            string RandomsForPortionOneAlphabets = "39757D3B97D3";
            string RandomsForPortionTwoAlphabets = "B95D73B95D73";
            string RandomsForPortionThreeAlphabets = "9B9B9B9B9B9B";
            string RandomsForPortionFourAlphabets = "95DB73DB5D57";
            string[] valuesArray = { "57D3957D3957", "D395D395D395", "7B395D7B395D", "93B57D93B57D", "D59B37D59B37",
            "397DB5397DB5", "37DB5937DB59", "D5397D5397D5", "7DB5937DB593", "573DB9573DB9" };
            string RandomValue = "";
            string FirstGuidLetter = FirstTenGuids.Remove(1, 9);
            char[] FirstGuidLetterChar = FirstGuidLetter.ToCharArray();
            //Before using the random char values, we would use the last six guid letters to define the order of the char values 
            string LastSixGuidLetters = LastNineGuids.Remove(0, 3);
            char[] LastSixGuidLettersChar = LastSixGuidLetters.ToCharArray();
            //Below are the strings used for finding the random values and also determinig the order of the random values
            string FirstSixAlphabets = "ABCDEF";
            string SixthTo12thAlphabets = "GHIJKL";
            string twelfthTo18thAlphabets = "MNOPQR";
            string LastSetOfAlphabets = "STUVWXYZ";
            string LeftPortionOfNumbers = "01234";
            string RightPortionOfNumbers = "56789";
            string numbers = "0123456789";
            //The orders would be assigned based on the guid letter... so the FirstSixAlphabets get order one, the
            //SixthTo12thAlphabets get order two, the twelfthTo18thAlphabets get order three, the LastSetOfAlphabets
            //get order four, the LeftPortionOfNumbers get order five, and the RightPortionOfNumbers get order six.
            string OrderOne = "01";
            string OrderTwo = "23";
            string OrderThree = "45";
            string OrderFour = "67";
            string OrderFive = "89";
            string OrderSix = "10";
            //This string would be used to concatenate all the chars into one place
            string randomValueOrder = "";
            string TempRandomValueOrder = "";
            // In this part, you're using a series of ternary operators to determine the appropriate order of characters
            // based on certain conditions. Each condition checks if the character c is contained in a specific set
            // (FirstSixAlphabets, SixthTo12thAlphabets, etc.). If the condition is true, it joins the corresponding
            // string array (OrderOne, OrderTwo, etc.) into a single string using string.Join("", array). If none of the
            // conditions are met, an empty string is concatenated to RandomValueOrder.
            foreach (char c in LastSixGuidLettersChar)
            {
                TempRandomValueOrder = FirstSixAlphabets.Contains(c.ToString().ToUpper()) ? OrderOne :
                                    SixthTo12thAlphabets.Contains(c.ToString().ToUpper()) ? OrderTwo :
                                    twelfthTo18thAlphabets.Contains(c.ToString().ToUpper()) ? OrderThree :
                                    LastSetOfAlphabets.Contains(c.ToString().ToUpper()) ? OrderFour :
                                    LeftPortionOfNumbers.Contains(c) ? OrderFive :
                                    RightPortionOfNumbers.Contains(c) ? OrderSix :
                                    "";
                randomValueOrder = randomValueOrder + TempRandomValueOrder;
            }
            //Here we use create the condition that picks the random value to use in our code using the first Guid letter
            RandomValue = FirstSixAlphabets.Contains(FirstGuidLetter.ToUpper()) ? RandomsForPortionOneAlphabets :
            SixthTo12thAlphabets.Contains(FirstGuidLetter.ToUpper()) ? RandomsForPortionTwoAlphabets :
            twelfthTo18thAlphabets.Contains(FirstGuidLetter.ToUpper()) ? RandomsForPortionThreeAlphabets :
            LastSetOfAlphabets.Contains(FirstGuidLetter.ToUpper()) ? RandomsForPortionFourAlphabets :
            numbers.Contains(FirstGuidLetter) ? valuesArray[Convert.ToInt32(FirstGuidLetter.ToString())].ToString() : "";
            //Here we Convert the Random value to upper and then into a char array
            char[] RandomValueChar = RandomValue.ToUpper().ToCharArray();
            //Here we want to shuffle the random value using the order we created
            string RandomValueShuffler = "";
            int RVO_Converter = 0;
            foreach (char c in randomValueOrder)
            {
                RVO_Converter = Convert.ToInt32(c.ToString());
                // Check if RVO_Converter is within the bounds of RandomValueChar
                if (RVO_Converter >= 0 && RVO_Converter < RandomValueChar.Length)
                {
                    RandomValueShuffler = RandomValueShuffler + RandomValueChar[RVO_Converter].ToString();
                }
            }
            //Converting the RandomValueShuffler to upper and char array before returning
            return RandomValueShuffler.ToUpper().ToCharArray();

        }
        // Method to perform advanced shuffling of a GUID value
        public string Advanced_G_Shuffler(string Hi_De_Value)
        {
            // Convert the input string to a character array
            char[] Hi_De_CharValue = Hi_De_Value.ToCharArray();

            // Reverse specific segments of the character array to shuffle the values
            // The parameters for Array.Reverse are (array, index, length)
            // Reverse segment 1: Characters 6 to 15 (10 characters)
            Array.Reverse(Hi_De_CharValue, 5, 10);
            // Reverse segment 2: Characters 19 to 28 (10 characters)
            Array.Reverse(Hi_De_CharValue, 18, 10);
            // Reverse segment 3: Characters 5 to 8 (4 characters)
            Array.Reverse(Hi_De_CharValue, 4, 4);
            // Reverse segment 4: Characters 27 to 30 (4 characters)
            Array.Reverse(Hi_De_CharValue, 26, 4);
            // Reverse segment 5: Characters 14 to 17 (4 characters)
            Array.Reverse(Hi_De_CharValue, 13, 4);
            // Reverse segment 6: Characters 18 to 20 (3 characters)
            Array.Reverse(Hi_De_CharValue, 17, 3);

            // Convert the modified character array back to a string
            string Hi_De_StringValue = new string(Hi_De_CharValue);
            // Return the shuffled string
            return Hi_De_StringValue;
        }
        // Method to perform advanced unshuffling of a GUID value
        public string Advanced_E_Shuffler(string Hi_De_Value)
        {
            // Convert the input string to a character array
            char[] Hi_De_CharValue = Hi_De_Value.ToCharArray();

            // Reverse specific segments of the character array to unshuffle the values
            // The parameters for Array.Reverse are (array, index, length)
            // Reverse segment 1: Characters 18 to 20 (3 characters)
            Array.Reverse(Hi_De_CharValue, 17, 3);
            // Reverse segment 2: Characters 14 to 17 (4 characters)
            Array.Reverse(Hi_De_CharValue, 13, 4);
            // Reverse segment 3: Characters 27 to 30 (4 characters)
            Array.Reverse(Hi_De_CharValue, 26, 4);
            // Reverse segment 4: Characters 5 to 8 (4 characters)
            Array.Reverse(Hi_De_CharValue, 4, 4);
            // Reverse segment 5: Characters 19 to 28 (10 characters)
            Array.Reverse(Hi_De_CharValue, 18, 10);
            // Reverse segment 6: Characters 6 to 15 (10 characters)
            Array.Reverse(Hi_De_CharValue, 5, 10);

            // Convert the modified character array back to a string
            string Hi_De_StringValue = new string(Hi_De_CharValue);

            // Return the unshuffled string
            return Hi_De_StringValue;
        }
    }
}
