using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;


namespace EEnnn.IO.Serialization {
    public class SerializationManager {

        public static void SerializationDemo(string[] args) {            
            String ResultsAsString = "";
            UserInfo OriginalUserInfo = new UserInfo("Gregory", "Myers", "gmyers@uab.edu"); // Consider using the full constructor to test all fields
            UserInfo AnotherUserInfo;            

            System.Console.WriteLine("Count: " + args.Length);
            for (int i = 0; i < args.Length; i++) {
                System.Console.WriteLine("args[ " + i + "] = " + args[i]);
            }

            OriginalUserInfo.Address = "123 Sample Way";
            OriginalUserInfo.City = "Nowhere";
            OriginalUserInfo.State = "AL";
            OriginalUserInfo.Zipcode = "12345";
            OriginalUserInfo.Balance = 100;
            OriginalUserInfo.DateTime = DateTime.Now;
            OriginalUserInfo.TimeSpan = DateTime.Now - DateTime.MinValue;

            if (args.Length <= 0) {
                help();
            } else if ((args.Length == 3) && (System.String.Compare( args[ 0 ], "/SerializationManager", true) == 0) && 
                (System.String.Compare(args[ 1 ], "/UserInfo", true) == 0 ) && 
                (System.String.Compare( args[ 2 ], "/String", true) == 0)) {
                
                // Note: No FromString() yet... conside writing it yourself?
                ResultsAsString = OriginalUserInfo.ToString();
                Console.WriteLine("Serialize: ToString()");
                Console.WriteLine(ResultsAsString);
                Console.WriteLine("Length: " + ResultsAsString.Length);
            } else if ((args.Length == 3) && (System.String.Compare( args[ 0 ], "/SerializationManager", true) == 0) && 
                (System.String.Compare(args[ 1 ], "/UserInfo", true) == 0 ) && 
                (System.String.Compare( args[ 2 ], "/Custom", true) == 0)) {

                ResultsAsString = OriginalUserInfo.ToCustom();
                Console.WriteLine("Serialize: ToCustom()");
                Console.WriteLine(ResultsAsString);
                Console.WriteLine("Length: " + ResultsAsString.Length);
                Console.WriteLine("Deserialize: FromCustom()");
                AnotherUserInfo = UserInfo.FromCustom(ResultsAsString);
                Console.WriteLine(AnotherUserInfo.ToCustom());
            } else if ((args.Length == 3) && (System.String.Compare( args[ 0 ], "/SerializationManager", true) == 0) &&
                (System.String.Compare(args[ 1 ], "/UserInfo", true) == 0 ) && 
                (System.String.Compare( args[ 2 ], "/CSV", true) == 0)) {

                ResultsAsString = OriginalUserInfo.ToCSV();
                Console.WriteLine("Serialize: ToCSV()");
                Console.WriteLine(ResultsAsString);
                Console.WriteLine("Length: " + ResultsAsString.Length);
                Console.WriteLine("Deserialize: FromCSV()");
                AnotherUserInfo = UserInfo.FromCSV(ResultsAsString);
                Console.WriteLine(AnotherUserInfo.ToCSV());
            } else if ((args.Length == 3) && (System.String.Compare( args[ 0 ], "/SerializationManager", true) == 0) &&
                (System.String.Compare(args[ 1 ], "/UserInfo", true) == 0 ) && 
                (System.String.Compare( args[ 2 ], "/XML", true) == 0)) {

                ResultsAsString = OriginalUserInfo.ToXML();
                Console.WriteLine("Serialize: ToXML()");
                Console.WriteLine(ResultsAsString);
                Console.WriteLine("Length: " + ResultsAsString.Length);
                ResultsAsString = ResultsAsString.Replace(" encoding=\"utf-16\"",""); // should NOT have to do this... will investigate further
                Console.WriteLine("Deserialize: FromXML()");
                AnotherUserInfo = UserInfo.FromXML(ResultsAsString);
                Console.WriteLine( AnotherUserInfo.ToXML());
            } else if ((args.Length == 3) && (System.String.Compare( args[ 0 ], "/SerializationManager", true) == 0) && 
                (System.String.Compare(args[ 1 ], "/UserInfo", true) == 0 ) && 
                (System.String.Compare( args[ 2 ], "/JSON", true) == 0)) {

                ResultsAsString = OriginalUserInfo.ToJSON();
                Console.WriteLine("Serialize: ToJSON()");
                Console.WriteLine(ResultsAsString);
                Console.WriteLine("Length: " + ResultsAsString.Length);
                Console.WriteLine("Deserialize: FromJSON()");
                AnotherUserInfo = UserInfo.FromJSON(ResultsAsString);
                Console.WriteLine(AnotherUserInfo.ToJSON());
            } else if ((args.Length == 3) && (System.String.Compare( args[ 0 ], "/SerializationManager", true) == 0) && 
                (System.String.Compare(args[ 1 ], "/UserInfo", true) == 0 ) && 
                (System.String.Compare( args[ 2 ], "/DataContract", true) == 0)) {

                ResultsAsString = OriginalUserInfo.ToDataContract();
                System.Console.WriteLine(OriginalUserInfo.ToString()); // for the sake of showing all the fields are there but not in the contract
                Console.WriteLine("Serialize: ToDataContract()");
                Console.WriteLine(ResultsAsString);
                Console.WriteLine("Length: " + ResultsAsString.Length);
                ResultsAsString = ResultsAsString.Replace(" encoding=\"utf-16\"",""); // should NOT have to do this... will investigate further
                Console.WriteLine("Deserialize: FromDataContract()");
                AnotherUserInfo = UserInfo.FromContract(ResultsAsString);
                System.Console.WriteLine(AnotherUserInfo.ToString()); // for the sake of showing not all the info made it to the new object because they were not marked
                Console.WriteLine(AnotherUserInfo.ToDataContract());
            } else {
                help();
            }
        }

        public static void help() {
            // Use a little reflection instead of hardcoding the name of the executable
            System.String ExecutableName = System.AppDomain.CurrentDomain.FriendlyName;

            System.Console.WriteLine("Usage (SerializationManager):");
            System.Console.WriteLine(ExecutableName + " /SerializationManager /UserInfo /String");
            System.Console.WriteLine(ExecutableName + " /SerializationManager /UserInfo /Custom");
            System.Console.WriteLine(ExecutableName + " /SerializationManager /UserInfo /CSV");
            System.Console.WriteLine(ExecutableName + " /SerializationManager /UserInfo /XML");
            System.Console.WriteLine(ExecutableName + " /SerializationManager /UserInfo /JSON");
            System.Console.WriteLine(ExecutableName + " /SerializationManager /UserInfo /DataContract");            
        }

    }

    // Note: this class is custom and CSV friendly as well as binary, XML and JSON serializable
    [Serializable] // Supports XML Serialization
    [DataContract()] // Supports DataContract Serialization
    public class UserInfo {
        [DataMember] private System.Guid guid;
        [DataMember] private System.String firstname;
        [DataMember] private System.String lastname;
        [DataMember] private System.String email;
        [DataMember] private System.String address;
        [DataMember] private System.String city;
        [DataMember] private System.String state;
        [DataMember] private System.String zipcode;
        [DataMember] private System.DateTime datetime;
        [DataMember] private System.TimeSpan timespan;
        // Note: I intentionally left [DataMember] attribute off of these members to show how you would hide values in the DataContract
        private System.Double balance;
        private System.UInt32 count;

        public Guid Guid {
            get => guid;
            set => guid = value; // Note: this is not ideal and is partially to facillitate this demo
        }
        public string Firstname {
            get => firstname;
            set => firstname = value;
        }
        public string Lastname {
            get => lastname;
            set => lastname = value;
        }
        public string Email {
            get => email;
            set => email = value;
        }
        public string Address {
            get => address;
            set => address = value;
        }
        public string City {
            get => city;
            set => city = value;
        }
        public string State {
            get => state;
            set => state = value;
        }
        public string Zipcode {
            get => zipcode;
            set => zipcode = value;
        }
        public double Balance {
            get => balance;
            set => balance = value;
        }

        [System.Text.Json.Serialization.JsonConverter(typeof(UInt32Convertor))] // See below...
        public UInt32 Count {
            get => count;
            set => count = value;
        }
        public DateTime DateTime { 
            get => datetime; 
            set => datetime = value;
        }
        public TimeSpan TimeSpan { 
            get => timespan; 
            set => timespan = value;
        }

        private UserInfo() {
            // Note: this parameterless constructor exists for the purposes of (de)serialization
            this.guid = System.Guid.NewGuid();
            // this.guid = null;
            this.firstname = "";
            this.lastname = "";
            this.email = "";
            this.address = "";
            this.city = "";
            this.state = "";
            this.zipcode = "";
            this.balance = 0.0;
            this.count = 0;
        }

        public UserInfo(String firstname, string lastname, string email) {
            this.guid = System.Guid.NewGuid();
            this.firstname = firstname;
            this.lastname = lastname;
            this.email = email; // need to validate or throw an exception
            this.address = "";
            this.city = "";
            this.state = "";
            this.zipcode = "";
            this.balance = 0.0;
            this.count = 0;
        }

        public override String ToString() {
            StringBuilder output = new StringBuilder();

            output.AppendLine("Guid:                        " + this.guid);
            output.AppendLine("Firstname:                   " + this.firstname);
            output.AppendLine("Lastname:                    " + this.lastname);
            output.AppendLine("Email:                       " + this.email);
            output.AppendLine("Address:                     " + this.address);
            output.AppendLine("City:                        " + this.city);
            output.AppendLine("State:                       " + this.state);
            output.AppendLine("Zipcode:                     " + this.zipcode);
            output.AppendLine("Balance:                     " + this.balance);
            output.AppendLine("Count:                       " + this.count);
            output.AppendLine("DateTime:                    " + this.datetime);
            output.Append("Timespan:                    " + this.timespan); // consider AppendLine

            return (output.ToString());
        }

        // ## Custom serialization and deserialization helpers
        public String ToCustom() {
            StringBuilder output = new StringBuilder();

            // Sure, we can manually access each of the fields/properties
            // ...but what if there was another way... using reflection
            // note: newlines and tabs are for the humans (not necessary for XML or JSON).

            // Note: using reflection.

            // You can also build the XML manually or by reflection.
            output.AppendLine("<" + this.GetType().Name + ">"); // opening tag based on class name
            foreach (System.Reflection.PropertyInfo propertyInfo in this.GetType().GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.Instance)) {
                output.Append("    <" + propertyInfo.Name + ">");
                output.Append(propertyInfo.GetValue(this));
                output.AppendLine("</" + propertyInfo.Name + ">");
            }
            output.Append("</" + this.GetType().Name + ">"); // closing tag based on class name; consider AppendLine

            // Can also do the ToCustom as a format seen in the ToString.  Remember to modify the corresponding FromCustom.
            // foreach (System.Reflection.PropertyInfo propertyInfo in this.GetType().GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.Instance)) {
            // System.Console.WriteLine(propertyInfo.Name);
            // System.Console.WriteLine(propertyInfo.GetValue(this));
            // System.Console.WriteLine(String.Format("{0,-20}{1,-20}", (propertyInfo.Name + ":"), propertyInfo.GetValue(this)));
            // output.Append( String.Format("{0,-20}{1,-20}", (propertyInfo.Name + ":"), propertyInfo.GetValue(this)) + Environment.NewLine);
            // }

            return (output.ToString());
        }

        public static UserInfo FromCustom(String input) {
            // Note: Could also do an overload with an XMLDocument
            UserInfo results = null;
            System.Xml.XmlDocument XmlDocument;
            System.Xml.XmlElement XmlElement;
            System.Reflection.PropertyInfo[] PropertyInfoArray;
            UInt32 index = 0;
            Boolean found = false;

            if ((input == null) || (input.Length == 0)) {
                throw new FormatException("Error: No valid input was provided!");
            } else {
                results = new UserInfo();
                PropertyInfoArray = typeof(UserInfo).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.Instance);

                XmlDocument = new System.Xml.XmlDocument();
                XmlDocument.LoadXml(input); // note: no namespace or schema provided
                // System.Console.WriteLine(XmlDocument.InnerXml);
                XmlElement = XmlDocument.DocumentElement;
                System.Console.WriteLine(XmlElement.Name);
                foreach (XmlElement ChildXmlElement in XmlElement.ChildNodes) {
                    // System.Console.WriteLine("  " + ChildXmlElement.Name);
                    // System.Console.WriteLine("  " + ChildXmlElement.InnerText);
                    index = 0;
                    found = false;
                    while ((found == false) && (index < PropertyInfoArray.Length)) {
                        if (System.String.CompareOrdinal(PropertyInfoArray[index].Name, ChildXmlElement.Name) == 0) {                            
                            System.Console.WriteLine("Note: Property found!");
                            System.Console.WriteLine("Note: Property type is '" + PropertyInfoArray[index].PropertyType.Name + "'");
                            // System.Console.WriteLine("Note: ChildXmlElement.value='" + ChildXmlElement.Value + "'"); // may be useful elsewhere...
                            System.Console.WriteLine("Note: ChildXmlElement.InnerText='" + ChildXmlElement.InnerText + "'");
                            found = true;
                            // TODO: need a try-catch and some more error checking.  
                            switch (PropertyInfoArray[index].PropertyType.Name) {
                                case nameof(System.Guid):
                                    PropertyInfoArray[index].SetValue(results, System.Guid.Parse(ChildXmlElement.InnerText));
                                    break;
                                case nameof(System.String):
                                    PropertyInfoArray[index].SetValue(results, (System.String)ChildXmlElement.InnerText);
                                    break;
                                case nameof(System.UInt32):
                                    PropertyInfoArray[index].SetValue(results, System.UInt32.Parse(ChildXmlElement.InnerText));
                                    break;
                                case nameof(System.Double):
                                    PropertyInfoArray[index].SetValue(results, System.Double.Parse(ChildXmlElement.InnerText));
                                    break;
                                default:
                                    System.Console.WriteLine("Warning: Unhandled type '" + PropertyInfoArray[index].PropertyType.Name);
                                    break;
                            }
                            // cast and assign the value to the property 
                        } else {
                            index++;
                        }
                    }
                    if (found == false) {
                        System.Console.WriteLine("Warning: No property was found for XmlElement: " + ChildXmlElement.Name);
                    }
                }
            }

            return (results);
        }

        // ## CSV serialization and deserialization helpers
        public String ToCSV() {
            String output = "";

            // https://learn.microsoft.com/en-us/dotnet/api/system.string.format?view=net-7.0
            output = String.Format("{0},{1},{2},{3},{4},{5},{6},{7},{8,0:F2},{9},{10},{11}",
                this.guid,
                this.firstname,
                this.lastname,
                this.email,
                this.address,
                this.city,
                this.state,
                this.zipcode,
                this.balance,
                this.count,
                this.datetime,
                this.timespan
                );

            return (output);
        }        

        public static UserInfo FromCSV(String input) {
            UserInfo results = null;
            String[] chunks;

            if ((input == null) || (input.Length == 0)) {
                throw new FormatException("Error: No valid input was provided!");
            } else if ((chunks = input.Split(",")).Length != 12) {
                throw new FormatException("Error: Incorrect number of elements in CSV input!");
            } else {
                // TODO: validation!
                results = new UserInfo();
                results.guid = System.Guid.Parse(chunks[0]);
                results.firstname = chunks[1];
                results.lastname = chunks[2];
                results.email = chunks[3];
                results.address = chunks[4];
                results.city = chunks[5];
                results.state = chunks[6];
                results.zipcode = chunks[7];
                results.balance = System.Convert.ToDouble(chunks[8]);
                results.count = System.Convert.ToUInt32(chunks[9]);
                results.datetime = System.DateTime.Parse(chunks[10]); // Note: Consider TryParse
                results.timespan = System.TimeSpan.Parse(chunks[11]); // Note: Consider TryParse
            }

            return (results);
        }


        // ## XML serialization and deserialization helpers
        public String ToXML() {
            // Note: this technique can also be utilized outside the class instace by calling the (typed) serializer on an object
            String output = "";
            // System.Xml.Serialization.XmlSerializer XmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(OriginalUserInfo));
            System.Xml.Serialization.XmlSerializer XmlSerializer = new System.Xml.Serialization.XmlSerializer(this.GetType());

            XmlSerializer.UnknownNode += UserInfo.XmlSerializer_UnknownNode;
            XmlSerializer.UnknownElement += UserInfo.XmlSerializer_UnknownElement;
            XmlSerializer.UnknownAttribute += UserInfo.XmlSerializer_UnknownAttribute;

            System.IO.StringWriter StringWriter = new System.IO.StringWriter();
            XmlSerializer.Serialize(StringWriter, this);

            output = StringWriter.ToString();
            
            return ( output );
        }

        public static UserInfo FromXML( String input) {
            // Note: Could also do an overload with an XMLDocument
            UserInfo results = null;
            System.Byte[] ByteArray;
            System.IO.MemoryStream MemoryStream;
            System.Xml.Serialization.XmlSerializer XmlSerializer;
            if ((input == null) || (input.Length == 0)) {
                throw new FormatException("Error: No valid input was provided!");
            } else {                
                ByteArray = System.Text.Encoding.ASCII.GetBytes(input);
                MemoryStream = new System.IO.MemoryStream(ByteArray);
                XmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(UserInfo));

                XmlSerializer.UnknownNode += UserInfo.XmlSerializer_UnknownNode;
                XmlSerializer.UnknownElement += UserInfo.XmlSerializer_UnknownElement;
                XmlSerializer.UnknownAttribute += UserInfo.XmlSerializer_UnknownAttribute;

                results = (UserInfo) XmlSerializer.Deserialize(MemoryStream); // Cast it to the correct type.
                MemoryStream.Close();
            }
            return (results);
        }

        private static void XmlSerializer_UnknownNode(object? sender, System.Xml.Serialization.XmlNodeEventArgs? e) {
            // TODO: Handle the potential of null input arguments
            System.Console.WriteLine(("Warning: Unknown Node."));
            System.Console.WriteLine(e.Name + ControlChars.Tab + e.Text);
        }

        private static void XmlSerializer_UnknownElement(object? sender, System.Xml.Serialization.XmlElementEventArgs e) {
            // TODO: Handle the potential of null input arguments
            System.Console.WriteLine(("Warning: Unknown Node."));
            System.Console.WriteLine("LineNumber: " + e.LineNumber);
            System.Console.WriteLine("LinePosition: " + e.LinePosition);
        }

        private static void XmlSerializer_UnknownAttribute(object? sender, System.Xml.Serialization.XmlAttributeEventArgs? e) {
            // TODO: Handle the potential of null input arguments
            System.Xml.XmlAttribute attr = e.Attr;
            System.Console.WriteLine("Warning: Unknown attribute.");
            System.Console.WriteLine(attr.Name + "='" + attr.Value + "'");
        }

        // ## JSON serialization and deserialization helpers
        public String ToJSON() {
            String output = "";
            System.Text.Json.JsonSerializerOptions options = new JsonSerializerOptions();

            options.WriteIndented = true;  // makes it more human friendly            
            output = System.Text.Json.JsonSerializer.Serialize<UserInfo>(this, options); // Note: this.GetType() does not appear to work here...
            // Note: alternate...
            // output = "{\"UserInfo\":" + output + "}";
            return (output);
        }

        public static UserInfo FromJSON( String input ) {
            UserInfo results = null;
            System.Text.Json.Nodes.JsonObject JsonObject;
            System.Text.Json.JsonDocument JsonDocument;
            System.Text.Json.JsonElement value;
            System.Text.Json.JsonSerializerOptions options = new JsonSerializerOptions();

            if ((input == null) || (input.Length == 0)) {
                throw new FormatException("Error: No valid input was provided!");
            } else if ((JsonDocument = System.Text.Json.JsonDocument.Parse(input)) is null) {
                throw new FormatException("Error: No valid JSON input was provided!");
            } else if (JsonDocument.RootElement.TryGetProperty("Guid", out value) == false) {
                throw new FormatException("Error: No valid JSON input was provided!");
            } else {
                JsonObject = System.Text.Json.Nodes.JsonObject.Create(JsonDocument.RootElement);
                results = System.Text.Json.JsonSerializer.Deserialize<UserInfo>(JsonObject);
            }

            return (results);
        }

        // ## Contract serialization and deserialization helpers
        public String ToDataContract() {
            String output = "";

            System.Runtime.Serialization.DataContractSerializer DataContractSerializer = new DataContractSerializer(this.GetType());

            System.IO.StringWriter StringWriter = new System.IO.StringWriter();
            System.Xml.XmlWriter XMLWriter = System.Xml.XmlWriter.Create(StringWriter);

            DataContractSerializer.WriteObject(XMLWriter, this);
            XMLWriter.Close();

            output = StringWriter.ToString();
            // output = this.ToString();

            return (output);
        }

        public static UserInfo FromContract(String input) {
            UserInfo results = null;
            System.Byte[] ByteArray;
            System.IO.MemoryStream MemoryStream;            
            System.Runtime.Serialization.DataContractSerializer DataContractSerializer = new DataContractSerializer(typeof(UserInfo));
            

            if ((input == null) || (input.Length == 0)) {
                throw new FormatException("Error: No valid input was provided!");
            } else {
                ByteArray = System.Text.Encoding.ASCII.GetBytes(input);
                MemoryStream = new System.IO.MemoryStream(ByteArray);

                results = (UserInfo) DataContractSerializer.ReadObject(MemoryStream); // Cast it to the correct type.
            }

            return (results);
        }
    }

    // Note: This is an example custom JSONConvertor.  Use this to handle null values, custom importing or exporting.
    // Apply decoration on approproate fields [System.Text.Json.Serialization.JsonConverter(typeof(UInt32Convertor))]
    public class UInt32Convertor : System.Text.Json.Serialization.JsonConverter<UInt32> {
        public override bool HandleNull => true;
        public override UInt32 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
            // throw new NotImplementedException();
            UInt32 Results = 0;

            try {
                System.Console.WriteLine("Using UInt32Convertor...");
                Results = reader.GetUInt32();
            } catch (System.Exception ex) {
                Results = 0;
                System.Console.WriteLine(ex.Message);
            }
            return Results;
        }
        public override void Write(Utf8JsonWriter writer, UInt32 value, JsonSerializerOptions options) {
            // throw new NotImplementedException();
            try {
                System.Console.WriteLine("Using UInt32Convertor...");
                System.Text.Json.JsonSerializer.Serialize(writer, value, options);
            } catch (System.Exception ex) {
                System.Text.Json.JsonSerializer.Serialize(writer, 0, options);
            }
        }
    }
}
