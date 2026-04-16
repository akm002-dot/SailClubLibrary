using Microsoft.Data.SqlClient;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace SailClubLibrary.Services
{
    public class BoatRepoAsync : Connection, IBoatRepoAsync
    {
        private string _getAllBoats = "SELECT * FROM Boat";
        private string _addBoat = "INSERT INTO Boat VALUES(@TheBoatType, @Model, @SailNumber, @EngineInfo, @Draft, @Width, @Length, @YearOfConstruction, @Id)";
        private string _getBoat = "SELECT * FROM Boat WHERE SailNumber = @SailNumber";
        private string _deleteBoat = "DELETE FROM Boat WHERE SailNumber = @SailNumber";
        private string _updateBoat = "UPDATE Boat SET TheBoatType = @TheBoatType, Model = @Model, SailNumber = @SailNumber, Draft = @Draft, Width = @Width, Length = @Length, YearOfConstruction = @YearOfConstruction, Id = @Id WHERE SailNumber = @SailNumber";
        private string _filteredBoats = "SELECT * FROM Boat LIKE ";

        public Task<int> Count => throw new NotImplementedException();

        public async Task<List<Boat>> GetAllBoatsAsync()
        {
            List<Boat> boats = new List<Boat>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand command = new SqlCommand(_getAllBoats, connection);
                    await command.Connection.OpenAsync();
                    SqlDataReader reader = await command.ExecuteReaderAsync();
                    Thread.Sleep(100);
                    while (reader.Read())
                    {
                        int Id = reader.GetInt32("Id");
                        BoatType theBoatType = Enum.Parse<BoatType>(reader.GetString("TheBoatType"));
                        string Model = reader.GetString("Model");
                        string SailNumber = reader.GetString("SailNumber");
                        string EngineInfo = reader.GetString("EngineInfo");
                        double Draft = reader.GetInt32("Draft");
                        double Width = reader.GetInt32("Width");
                        double Length = reader.GetInt32("Length");
                        string YearOfConstruction = reader.GetString("YearOfConstruction");

                        Boat boat = new Boat(Id, theBoatType, Model, SailNumber, EngineInfo, Draft, Width, Length, YearOfConstruction);
                        boats.Add(boat);
                    }
                    reader.Close();
                }
                catch (SqlException sqlExp)
                {
                    Console.WriteLine("Database error" + sqlExp.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Generel fejl: " + ex.Message);
                }
                finally
                {

                }
            }
            return boats;
        }

        public async Task<bool> AddBoatAsync(Boat boat)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand command = new SqlCommand(_addBoat, connection);
                    await command.Connection.OpenAsync();
                    command.Parameters.AddWithValue("@TheBoatType", boat.TheBoatType.ToString());
                    command.Parameters.AddWithValue("@Model", boat.Model);
                    command.Parameters.AddWithValue("@SailNumber", boat.SailNumber);
                    command.Parameters.AddWithValue("@EngineInfo", boat.EngineInfo);
                    command.Parameters.AddWithValue("@Draft", boat.Draft);
                    command.Parameters.AddWithValue("@Width", boat.Width);
                    command.Parameters.AddWithValue("@Length", boat.Length);
                    command.Parameters.AddWithValue("@YearOfConstruction", boat.YearOfConstruction);
                    command.Parameters.AddWithValue("@Id", boat.Id);
                    int numberOfRows = await command.ExecuteNonQueryAsync();
                    return numberOfRows == 1;

                }
                catch (SqlException sqlExp)
                {
                    Console.WriteLine("Database error" + sqlExp.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Generel fejl: " + ex.Message);
                }
                finally
                {

                }
                return false;
            }
        }
        public async Task<List<Boat>> FilterBoatsAsync(string filterCriteria)
        {
            throw new NotImplementedException();
            //    using SqlConnection connection = new SqlConnection(connectionString);
            //    try
            //    {

            //        SqlCommand command = new SqlCommand(_filteredBoats, connection);
            //        await command.Connection.OpenAsync();

            //    }
            //    catch (SqlException sqlExp)
            //    {
            //        Console.WriteLine($"sql exception message: {sqlExp.Message}");
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine($"exception message: {ex.Message}");
            //    }
            //    finally
            //    {

            //    }
            //Task<List<Boat>> filteredBoats = new Task<List<Boat>>();
            //foreach (Boat boat in _boats.Values)
            //{
            //    if (boat.Model.ToLower().Contains(filterCriteria.ToLower()))
            //    {
            //        filteredBoats.Add(boat);
            //    }
            //}
            //return filteredBoats;
        }



        public async Task RemoveBoatAsync(string sailNumber)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                SqlCommand command = new SqlCommand(_deleteBoat, connection);
                await command.Connection.OpenAsync();
                command.Parameters.AddWithValue("@SailNumber", sailNumber);
                int numberOfRows = await command.ExecuteNonQueryAsync();
            }
            catch (SqlException sqlExp)
            {
                Console.WriteLine($"sql exception message: {sqlExp.Message}");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"exception message: {ex.Message}");
            }
            finally
            {

            }
        }

        public async Task<Boat?> SearchBoatAsync(string sailNumber)
        {
            Boat boat = null;
            using SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                SqlCommand command = new SqlCommand(_getBoat, connection);
                await command.Connection.OpenAsync();
                command.Parameters.AddWithValue("@SailNumber", sailNumber);
                SqlDataReader reader = await command.ExecuteReaderAsync();
                
                if (reader.Read())
                {
                    //@TheBoatType, @Model, @SailNumber, @EngineInfo, @Draft, @Width, @Length, @YearOfConstruction, @Id
                    //        public Boat(int id, BoatType boatType, string model, string sailNumber, string engineInfo,
                    //double draft, double width, double length, string yearOfConstruction)
                    BoatType boatType = Enum.Parse<BoatType>(reader.GetString("TheBoatType"));
                    string model = reader.GetString("Model");
                    string engineInfo = reader.GetString("EngineInfo");
                    double draft = reader.GetInt32("Draft");
                    double width = reader.GetInt32("Width");
                    double length = reader.GetInt32("Length");
                    string yearOfConstruction = reader.GetString("YearOfConstruction");
                    int id = reader.GetInt32("Id");
                    boat = new Boat(id, boatType, model, sailNumber, engineInfo, draft, width, length, yearOfConstruction);
                }
                reader.Close();
            }
            catch (SqlException sqlExp)
            {
                Console.WriteLine($"sql exception message: {sqlExp.Message}");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"exception message: {ex.Message}");
            }
            finally
            {

            }
            return boat;
        }

        public async Task UpdateBoatAsync(Boat boat)
        {
            //Task<Boat> existingBoat = SearchBoatAsync(boat.SailNumber);
            //if (boat1 == null)
            //{
            //    return null;
            //}
            using SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                SqlCommand command = new SqlCommand(_updateBoat, connection);
                await command.Connection.OpenAsync();
                //command.Parameters.AddWithValue("@SailNumber", boat.SailNumber);
                command.Parameters.AddWithValue("@TheBoatType", boat.TheBoatType.ToString());
                command.Parameters.AddWithValue("@Model", boat.Model);
                command.Parameters.AddWithValue("@SailNumber", boat.SailNumber);
                command.Parameters.AddWithValue("@Draft", boat.Draft);
                command.Parameters.AddWithValue("@Width", boat.Width);
                command.Parameters.AddWithValue("@Length", boat.Length);
                command.Parameters.AddWithValue("@YearOfConstruction", boat.YearOfConstruction);
                command.Parameters.AddWithValue("@Id", boat.Id);
                int numberOfRows = await command.ExecuteNonQueryAsync();
            }
            catch (SqlException sqlExp)
            {
                Console.WriteLine($"sql exception message: {sqlExp.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"exception message: {ex.Message}");
            }
            finally
            {

            }
        }        
    }
}
