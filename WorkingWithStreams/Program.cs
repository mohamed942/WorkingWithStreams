using System.IO;
using System.Xml;
using System;
using static System.IO.Path;
using static System.Console;
using static System.Environment;

namespace WorkingWithStreams
{
    public partial class Program
    {
        static void Main(string[] args)
        {

            #region Write and read from stream to text full
            SectionTitle("Writing to text streams");
            // define a file to write to
            string textFile = Combine(CurrentDirectory, "streams.txt");

            // create a text file and return a helper writer
            StreamWriter writer = File.CreateText(textFile);

            foreach (var item in Viper.CallSigns)
            {
                writer.WriteLine(item);
            }
            writer.Close();
            WriteLine("{0} contains {1:N0} bytes.",
             arg0: textFile,
             arg1: new FileInfo(textFile).Length);
            WriteLine(File.ReadAllText(textFile));
            #endregion

            #region Write and read from stream to Xml file
            SectionTitle("Writing to xml stream");

            // define a file path to write to
            string xmlFile = Combine(CurrentDirectory, "streams.xml");
            // declare variables for the filestream and XML writer
            FileStream? xmlFileStream = null;
            XmlWriter? xml = null;
            try
            {
                // create the filestream and XML writer
                xmlFileStream = File.Create(xmlFile);
                xml = XmlWriter.Create(xmlFileStream,new XmlWriterSettings { Indent = true });
                // write the XML declaration
                xml.WriteStartDocument();

                // write the root element
                xml.WriteStartElement("callsigns");

                // enumerate the strings, writing each one to the stream
                foreach (var item in Viper.CallSigns)
                {
                    xml.WriteElementString("callsign", item);
                }
                xml.WriteEndElement();
                // close helper and stream
                xml.Close();
                xmlFileStream.Close();
            }
            catch (IOException ex)
            {
                WriteLine($"{ex.GetType()} says {ex.Message}");
            }
            finally
            {
                if (xml != null)
                {
                    xml.Dispose();
                    WriteLine("The XML writer's unmanaged resources have been disposed.");
                }
                if (xmlFileStream != null)
                {
                    xmlFileStream.Dispose();
                    WriteLine("The file stream's unmanaged resources have been disposed.");
                 }
            }
            #endregion

            #region Compress


            SectionTitle("Compressing streams");
            Compress(algorithm: "gzip");
            Compress(algorithm: "brotli");

            
            #endregion
            ReadKey();
        }
    }
}
