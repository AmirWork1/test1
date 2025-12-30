
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO; // חובה
using System.Linq;
using System.Diagnostics;

namespace TestProject1.AlgoFun
{
    public class FuncToTest
    {   private Random _rnd = new Random();
        
        private const string _appExePath = @"C:\App\YourSoftware.exe";

        private const string SOURCFOLDER = @"C:\Users\User\Desktop\prcticomEp\Originals";
        private const string WORKFOLDER = @"C:\Users\User\Desktop\prcticomEp\WorkArea";
        // פונקציה להכנת סביבת העבודה
        public void PrepareWorkEnvironmet()
        {
            // תיקיית המקור - בה יש את הקבצים התקינים (שאסור לגעת בהם)
            // שים לב: שיניתי את השם כדי שלא יהיה זהה לתיקיית העבודה!
            string sourceFolder = SOURCFOLDER; 
            
            // תיקיית העבודה - לכאן נעתיק ונשבש
            string workFolder =WORKFOLDER ;

            Console.WriteLine("--- Start Setup Flow ---");

            // 1. יצירת תיקיות אם לא קיימות
            if (!Directory.Exists(workFolder)) Directory.CreateDirectory(workFolder);
            if (!Directory.Exists(sourceFolder)) Directory.CreateDirectory(sourceFolder);

            // 2. חיפוש קבצים במקור
            string[] filesFound = Directory.GetFiles(sourceFolder, "*.csv");

            if (filesFound.Length == 0)
            {
                // אם אין קבצים, ניצור אחד דמה כדי שהבדיקה לא תיכשל סתם
                string dummyFile = Path.Combine(sourceFolder, "GoodFile.csv");
                File.WriteAllText(dummyFile, "Name,Id,City\nTest,123,TelAviv");
                filesFound = new string[] { dummyFile };
                Console.WriteLine("Created a dummy file because folder was empty.");
            }
            else
            {
                Console.WriteLine($"Found {filesFound.Length} files in source.");
            }

            // 3. העתקה מהמקור לחדר העבודה
            foreach (string file in filesFound)
            {
                string fileName = Path.GetFileName(file);
                string destPath = Path.Combine(workFolder, fileName);
                File.Copy(file, destPath, true); // true = דרוס אם קיים
                Console.WriteLine($"Copied: {fileName}");
            }
        }

        // --- פונקציות השיבוש ---

        public string Corrupt_CommasToSemicolons(string content)
        {
            return content.Replace(",", ";");
        }

        public string Corrupt_SwapTypes(string content)
        {
            var lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            var newLines = new List<string>();
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var cells = line.Split(',');
                
                // לולאה שמשנה את התוכן בכל תא
                for (int i = 0; i < cells.Length; i++)
                {
                    string cell = cells[i];
                    // אם זה מספר -> הפוך לטקסט, אחרת -> מספר
                    if (int.TryParse(cell, out _))
                    {
                        cells[i] = "NOT_A_NUMBER";
                    }
                    else
                    {
                        cells[i] = "99999";
                    }
                }
                newLines.Add(string.Join(",", cells));
            }
            return string.Join(Environment.NewLine, newLines);
        }

        public string Corrupt_DuplicateRow(string content)
        {
            var lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None).ToList();
            if (lines.Count > 1)
            {
                // משכפל את השורה השנייה (אינדקס 1)
                string rowToDuplicate = lines[1];
                lines.Insert(1, rowToDuplicate);
            }
            return string.Join(Environment.NewLine, lines);
        }
       
        //SQL INJEECTOIN TEST
        public void CorruotSqlInjection(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                return;
            }
            string content = File.ReadAllText(filePath);
            
            var lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None).ToList();
            if (lines.Count <= 1)
            {
                Console.WriteLine($"{filePath} is empty.");
                return;
            }

            string[] sqlInjectio = new string[]
            {
                "' OR '1'='1",
                "'; DROP TABLE Users; --",
                "'; WAITFOR DELAY '0:0:5'--",
                "admin' --",
                "UNION SELECT 1, 'hacked', 3 --"
            };
            int randomRow = _rnd.Next(1,lines.Count);

            while (string.IsNullOrWhiteSpace(lines[randomRow]) && lines.Count > 1)
            {
                randomRow = _rnd.Next(1,lines.Count);
            }
            var cells = lines[randomRow].Split(',');
            int randCell = _rnd.Next(0, cells.Length);
            
            string selectSqlInj = sqlInjectio[_rnd.Next(sqlInjectio.Length)];
            
            Console.WriteLine($"Sql injection: {selectSqlInj} into Row {randomRow}, Cell {randCell} ");
            
            cells[randCell] = selectSqlInj;
            lines[randomRow] = string.Join(",", cells);
            
            File.WriteAllText(filePath, string.Join(Environment.NewLine, lines));
        }
        
       // Empty Folder up load
       public void CreateEmptyFolderInSystem(string systemInputFolder)
       {
           if (!Directory.Exists(systemInputFolder))
           {
               Directory.CreateDirectory(systemInputFolder);
           }
           string emptyFolderName = "EmptyFolderTest";
           string emptyFolderPath = Path.Combine(systemInputFolder, emptyFolderName);
           if(Directory.Exists(emptyFolderPath))
           {
               Directory.Delete(emptyFolderPath, true);
               Console.WriteLine($"Folder {emptyFolderPath} deleted.");
               
           }
           Directory.CreateDirectory(emptyFolderPath);
           Console.WriteLine($"Folder to test  {emptyFolderPath} created.");
           
       }
       // Change extension you 
       public string Corrupt_ChangeExtension(string filePath, string newExtension = ".txt")
       {
           if (!File.Exists(filePath))
           {
               Console.WriteLine($"File not found: {filePath}");
               return null;
           }
           string newFilePath = Path.ChangeExtension(filePath, newExtension);
           File.Move(filePath, newFilePath);
           Console.WriteLine($"File {filePath} moved.");
           return newFilePath;
           
       }

        //Change dtae
        public void Corrupt_DateToAncientHistory(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                return;
            }
            string content = File.ReadAllText(filePath);
            var lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None).ToList();
            if(lines.Count <= 1)
            {
                return;
            }

            bool changMade = false;
            for (int i = 1; i < lines.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }
                var cells = lines[i].Split(',');
                for (int j = 0; j < cells.Length; j++)
                {
                    if (DateTime.TryParse(cells[j], out DateTime date))
                    {
                        cells[j] = "01/01/1850";
                        changMade = true;
                    }
                }

                if (changMade)
                {
                    File.WriteAllText(filePath, string.Join(Environment.NewLine, lines));
                    Console.WriteLine($"[Date Corruption] Changed dates to pre-1900 in file: {Path.GetFileName(filePath)}");
                }
                else
                {
                    Console.WriteLine("No dates found to corrupt.");
                }
                
            }
        }
        // Dubel id
        public void Corrupt_DuplicateId(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return;
            }
            var lines = File.ReadAllLines(filePath);
            if (lines.Length < 3)
            {
                Console.WriteLine("Not enough rows to duplicate IDs.");
                return;
            }

            int idColum = 1;
            var firstCell = lines[1].Split(',');
            if (firstCell.Length <= idColum)
            {
                return;
                
            }
            string idToDuplicate = firstCell[idColum];
            int rndRow = _rnd.Next(2, lines.Length);
            
            var targetRow = lines[rndRow].Split(',');
            if (targetRow.Length <= idColum)
            {
                return;
            }
            Console.WriteLine($"[Duplicate ID] Copying ID '{idToDuplicate}' to Row {rndRow}");
            targetRow[idColum] = idToDuplicate;
            
            lines[rndRow] = string.Join(",", targetRow);
            File.WriteAllLines(filePath, lines);
            
        }
        //add to Row
        public void Corrupt_AddExtraValue(string filePath)
        {
            if (!File.Exists(filePath)) return;
            var lines = File.ReadAllLines(filePath).ToList();
            if (lines.Count <= 1) return;

            int randomRow = _rnd.Next(1, lines.Count); // בחירת שורה אקראית
    
            lines[randomRow] = lines[randomRow] + ",EXTRA_DATA";
    
            Console.WriteLine($"[Add Value] Added extra column to Row {randomRow}");
            File.WriteAllLines(filePath, lines);
        }
        //remov value
        public void Corrupt_RemoveLastValue(string filePath)
        {
            if (!File.Exists(filePath)) return;
            var lines = File.ReadAllLines(filePath).ToList();
            if (lines.Count <= 1) return;

            int randomRow = _rnd.Next(1, lines.Count);
    
            int lastCommaIndex = lines[randomRow].LastIndexOf(',');
    
            if (lastCommaIndex > 0)
            {
                string original = lines[randomRow];
                lines[randomRow] = original.Substring(0, lastCommaIndex);
        
                Console.WriteLine($"[Remove Value] Removed last column from Row {randomRow}");
                File.WriteAllLines(filePath, lines);
            }
        }
        //remov hader
        public void Corrupt_RemoveHeaderColumn(string filePath)
        {
            if (!File.Exists(filePath)) return;
            var lines = File.ReadAllLines(filePath).ToList();
            if (lines.Count == 0) return;

            string header = lines[0];
            int lastCommaIndex = header.LastIndexOf(',');

            if (lastCommaIndex > 0)
            {
                lines[0] = header.Substring(0, lastCommaIndex);
        
                Console.WriteLine("[Header Corruption] Removed last column name from Header");
                File.WriteAllLines(filePath, lines);
            }
        }
        // lock file
        public void Test_LockedFile_Scenario(string filePath, string systemInputPath)
        {
            string fileName = Path.GetFileName(filePath);
            string destPath = Path.Combine(systemInputPath, fileName);
            File.Copy(filePath, destPath, true);

            Console.WriteLine("[Locked File] Locking the file...");
    
            using (FileStream fs = File.Open(destPath, FileMode.Open, FileAccess.Read, FileShare.None))
            {
        
                RunExteranlSoftware(); 
            }
        }
        //long string
        public void Corrupt_LongString(string filePath)
        {
            if (!File.Exists(filePath)) return;
            var lines = File.ReadAllLines(filePath).ToList();
            if (lines.Count <= 1) return;

            string longString = new string('A', 5000); 

            int randomRow = _rnd.Next(1, lines.Count);
            var cells = lines[randomRow].Split(',');
    
            cells[0] = longString;

            lines[randomRow] = string.Join(",", cells);
            File.WriteAllLines(filePath, lines);
            Console.WriteLine($"[Long String] Injected 5000 chars into Row {randomRow}");
        }
        // Empty file
        public void CreateZeroByteFile(string systemInputFolder)
        {
            string fileName = "ZeroByte.csv";
            string fullPath = Path.Combine(systemInputFolder, fileName);
    
            File.Create(fullPath).Close();
    
            Console.WriteLine($"[Zero Byte] Created empty file at {fullPath}");
        }
       // Special Chars
       public void Corrupt_SpecialChars(string filePath)
       {
           if (!File.Exists(filePath)) return;
           var lines = File.ReadAllLines(filePath).ToList();
           if (lines.Count <= 1) return;

           string nastyString = "שָׁלוֹם@!#$😊Test"; 

           int randomRow = _rnd.Next(1, lines.Count);
           var cells = lines[randomRow].Split(',');
    
           cells[0] = nastyString;

           lines[randomRow] = string.Join(",", cells);
    
           File.WriteAllLines(filePath, lines, System.Text.Encoding.UTF8);
           Console.WriteLine($"[Special Chars] Injected '{nastyString}' into Row {randomRow}");
       }
        // --- פונקציות ניהול והרצה ---

        public void RunExteranlSoftware()
        {
            Console.WriteLine("Attempting to run external software...");
            try
            {
                if (!File.Exists(_appExePath))
                {
                    Console.WriteLine($"Warning: EXE not found at {_appExePath}. Skipping execution.");
                    return;
                }

                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.FileName = _appExePath;
                using (Process process = Process.Start(startInfo))
                {
                    process.WaitForExit(5000);
                }
                Console.WriteLine("Software ran successfully.");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error running software: {e.Message}");
            }
        }

        // פונקציה שמעבירה את הקובץ המשובש מתיקיית העבודה לתיקיית היעד של התוכנה
        public void SendFileToSystemInput(string fullPathToWorkFile, string systemInputFolder)
        {
            if (!Directory.Exists(systemInputFolder))
            {
                Directory.CreateDirectory(systemInputFolder);
            }

            string fileName = Path.GetFileName(fullPathToWorkFile);
            string finalDest = Path.Combine(systemInputFolder, fileName);
            
            File.Copy(fullPathToWorkFile, finalDest, true);
            Console.WriteLine($"[SENT] {fileName} -> System Input Folder");
        }
    }
}