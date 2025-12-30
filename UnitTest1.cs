
using NUnit.Framework;
using TestProject1.AlgoFun;
using System;
using System.IO;
using System.Threading;
using System.Linq;

namespace TestProject1
{
    [TestFixture]
    public class Tests
    {
        FuncToTest _algo;
        
        string _workDirBase = @"C:\Users\User\Desktop\prcticomEp\WorkArea"; 
        string _appInputFolder = @"C:\App\Input"; 

        [SetUp]
        public void Setup()
        {
            _algo = new FuncToTest();
        }

        private string GetFirstCsvFile()
        {
            var files = Directory.GetFiles(_workDirBase, "*.csv");
            if (files.Length == 0)
            {
                Assert.Fail("No CSV files found in WorkDirectory. Setup failed.");
            }
            return files[0];
        }
            // ==========================================
            // Group 1: Content Corruption (In-Place Edit)
            // These functions modify the file directly.
            // ==========================================


       
        [Test]
        public void Test_SqlInjection()
        {
            Console.WriteLine("\n--- Test: SQL Injection ---");
            _algo.PrepareWorkEnvironmet();
            
            string file = GetFirstCsvFile();
            
            // שיבוש
            _algo.CorruotSqlInjection(file);
            
            // שליחה והרצה
            _algo.SendFileToSystemInput(file, _appInputFolder);
            _algo.RunExteranlSoftware();
        }

        [Test]
        public void Test_Date_AncientHistory()
        {
            Console.WriteLine("\n--- Test: Ancient Dates (1850) ---");
            _algo.PrepareWorkEnvironmet();
            
            string file = GetFirstCsvFile();
            
            _algo.Corrupt_DateToAncientHistory(file);
            
            _algo.SendFileToSystemInput(file, _appInputFolder);
            _algo.RunExteranlSoftware();
        }

        [Test]
        public void Test_Duplicate_Id()
        {
            Console.WriteLine("\n--- Test: Duplicate ID ---");
            _algo.PrepareWorkEnvironmet();
            
            string file = GetFirstCsvFile();

            _algo.Corrupt_DuplicateId(file); 
            
            _algo.SendFileToSystemInput(file, _appInputFolder);
            _algo.RunExteranlSoftware();
        }

        [Test]
        public void Test_Add_Extra_Column()
        {
            Console.WriteLine("\n--- Test: Extra Column Data ---");
            _algo.PrepareWorkEnvironmet();
            
            string file = GetFirstCsvFile();
            
            _algo.Corrupt_AddExtraValue(file);
            
            _algo.SendFileToSystemInput(file, _appInputFolder);
            _algo.RunExteranlSoftware();
        }

        [Test]
        public void Test_Remove_Last_Value()
        {
            Console.WriteLine("\n--- Test: Missing Value ---");
            _algo.PrepareWorkEnvironmet();
            
            string file = GetFirstCsvFile();
            
            _algo.Corrupt_RemoveLastValue(file);
            
            _algo.SendFileToSystemInput(file, _appInputFolder);
            _algo.RunExteranlSoftware();
        }

        [Test]
        public void Test_Remove_Header()
        {
            Console.WriteLine("\n--- Test: Corrupt Header ---");
            _algo.PrepareWorkEnvironmet();
            
            string file = GetFirstCsvFile();
            
            _algo.Corrupt_RemoveHeaderColumn(file);
            
            _algo.SendFileToSystemInput(file, _appInputFolder);
            _algo.RunExteranlSoftware();
        }
        
        [Test]
        public void Test_Long_String()
        {
            Console.WriteLine("\n--- Test: Long String (Buffer Overflow) ---");
            _algo.PrepareWorkEnvironmet();
            
            string file = GetFirstCsvFile();
            
            _algo.Corrupt_LongString(file);
            
            _algo.SendFileToSystemInput(file, _appInputFolder);
            _algo.RunExteranlSoftware();
        }

        [Test]
        public void Test_Special_Characters()
        {
            Console.WriteLine("\n--- Test: Special Characters / Emoji ---");
            _algo.PrepareWorkEnvironmet();
            
            string file = GetFirstCsvFile();
            
            _algo.Corrupt_SpecialChars(file);
            
            _algo.SendFileToSystemInput(file, _appInputFolder);
            _algo.RunExteranlSoftware();
        }

                
        // ==========================================
        // Group 2: File System & System Scenarios
        // ==========================================



        [Test]
        public void Test_Empty_Folder_Upload()
        {
            Console.WriteLine("\n--- Test: Empty Folder ---");
            
            _algo.CreateEmptyFolderInSystem(_appInputFolder);
            
            _algo.RunExteranlSoftware();
        }

        [Test]
        public void Test_Zero_Byte_File()
        {
            Console.WriteLine("\n--- Test: Zero Byte File ---");
            
            _algo.CreateZeroByteFile(_appInputFolder);
            
            _algo.RunExteranlSoftware();
        }

        [Test]
        public void Test_Bad_Extension()
        {
            Console.WriteLine("\n--- Test: Change Extension (.txt) ---");
            _algo.PrepareWorkEnvironmet();
            
            string file = GetFirstCsvFile();
            
            string newPath = _algo.Corrupt_ChangeExtension(file, ".txt");
            
            if (newPath != null)
            {
                _algo.SendFileToSystemInput(newPath, _appInputFolder);
                _algo.RunExteranlSoftware();
            }
            else
            {
                Assert.Fail("Failed to change extension.");
            }
        }

        [Test]
        public void Test_Locked_File()
        {
            Console.WriteLine("\n--- Test: Locked File Scenario ---");
            _algo.PrepareWorkEnvironmet();
            string file = GetFirstCsvFile();

           
            _algo.Test_LockedFile_Scenario(file, _appInputFolder);
        }

        
        // ==========================================
        // Group 3: String Manipulation (Legacy Style)
        // Functions that return a string and require manual saving.
        // ==========================================

        [Test]
        public void Test_Corrupt_Commas()
        {
            Console.WriteLine("\n--- Test: Corrupt Commas (Old style) ---");
            _algo.PrepareWorkEnvironmet();
            string file = GetFirstCsvFile();

            string content = File.ReadAllText(file);

            string newContent = _algo.Corrupt_CommasToSemicolons(content);
            
            File.WriteAllText(file, newContent);

            _algo.SendFileToSystemInput(file, _appInputFolder);
            _algo.RunExteranlSoftware();
        }

        [Test]
        public void Test_Swap_Types()
        {
            Console.WriteLine("\n--- Test: Swap Types (Old style) ---");
            _algo.PrepareWorkEnvironmet();
            string file = GetFirstCsvFile();

            string content = File.ReadAllText(file);
            string newContent = _algo.Corrupt_SwapTypes(content);
            File.WriteAllText(file, newContent);

            _algo.SendFileToSystemInput(file, _appInputFolder);
            _algo.RunExteranlSoftware();
        }
    }
}
