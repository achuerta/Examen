using Microsoft.Data.SqlClient;
using Shared.Entities;
using Shared.Responses;
using System.Data;
using System.Text.Json;

namespace ApiExamen;

public class ClsExamen(int opcion)
{
    private static readonly string cadenaConexion = "Data Source=.\\SQLEXPRESS;Initial Catalog=Examen;Trusted_Connection=True;TrustServerCertificate=True;";
    private static readonly string ApiHost = "https://localhost:7054";
    private int _opcion = opcion;

    public async Task<ActionResponse<string>> AgregarExamen(Examen examen)
    {
        ActionResponse<string> actionResponse = new ActionResponse<string>
        {
            WasSuccess = false,
            Message = string.Empty,
            Result  = null
        };
        if (_opcion == 1)
        {
            try
            {
                using SqlConnection con = new(cadenaConexion);
                con.Open();
                using SqlCommand cmd = new("spAgregar", con);
                cmd.CommandType = CommandType.StoredProcedure;

                var parms = new SqlParameter[]
                {
                        new("@Nombre",value : examen.Nombre),
                        new("@Descripcion",value : examen.Descripcion)
                };

                cmd.Parameters.AddRange(parms);

                var execute = cmd.ExecuteNonQuery();
                if (execute > 0)
                {
                    actionResponse = new ActionResponse<string>
                    {
                        WasSuccess = true,
                        Result = "Datos guardados correctamente"
                    };
                }
            }
            catch (Exception ex)
            {
                return new ActionResponse<string> { WasSuccess = false, Message = ex.Message };
            }
        }
        if (_opcion == 2)
        {
            using HttpClient client = new();
            try
            {
                string jsonString = JsonSerializer.Serialize(examen);
                var content = new StringContent(jsonString, System.Text.Encoding.UTF8, "application/json");
                HttpResponseMessage responseHttp = await client.PostAsync($"{ApiHost}/examen", content);
                if (responseHttp.IsSuccessStatusCode)
                {
                    var json = await responseHttp.Content.ReadAsStringAsync();
                    var opciones = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var apiData = JsonSerializer.Deserialize<ActionResponse<string>>(json, opciones);

                    if (apiData != null)
                    {
                        actionResponse = apiData;
                    }
                }
                else
                {
                    actionResponse.Message = $"Error API: {responseHttp.StatusCode}";
                }

            }
            catch (HttpRequestException ex)
            {
                return new ActionResponse<string> { WasSuccess = false, Message = ex.Message };
            }
        }

        return actionResponse!;
    }
    public async Task<ActionResponse<string>> ActualizarExamen(Examen examen)
    {
        ActionResponse<string> actionResponse = new()
        {
            WasSuccess = false,
            Message = string.Empty,
            Result = null
        };
        if (_opcion == 1)
        {
            try
            {
                using SqlConnection con = new(cadenaConexion);
                con.Open();
                using SqlCommand cmd = new("spActualizar", con);
                cmd.CommandType = CommandType.StoredProcedure;

                var parms = new SqlParameter[]
                {
                            new ("@idExamen",value : examen.IdExamen),
                            new ("@Nombre",value : examen.Nombre),
                            new ("@Descripcion",value : examen.Descripcion)
                };

                cmd.Parameters.AddRange(parms);

                var responseBD = cmd.ExecuteNonQuery();
                if (responseBD > 0)
                {
                     actionResponse = new ActionResponse<string>
                    {
                        WasSuccess = true,
                        Message = string.Empty,
                        Result = "Datos Actualizados Correctamente"
                    };
                }
            }
            catch (Exception ex)
            {
                return new ActionResponse<string> { WasSuccess = false, Message = ex.Message };
            }
        }
        if (_opcion == 2)
        {
            using HttpClient client = new();
            try
            {
                string jsonString = JsonSerializer.Serialize(examen);
                var content = new StringContent(jsonString, System.Text.Encoding.UTF8, "application/json");
                HttpResponseMessage responseHttp = await client.PutAsync($"{ApiHost}/examen", content);

                if (responseHttp.IsSuccessStatusCode)
                {
                    var json = await responseHttp.Content.ReadAsStringAsync();
                    var opciones = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var apiData = JsonSerializer.Deserialize<ActionResponse<string>>(json, opciones);

                    if (apiData != null)
                    {
                        actionResponse = apiData;
                    }
                }
                else
                {
                    actionResponse.Message = $"Error API: {responseHttp.StatusCode}";
                }
            }
            catch (HttpRequestException ex)
            {
                return new ActionResponse<string> { WasSuccess = false, Message = ex.Message };
            }
        }

        return actionResponse!;
    }
    public async Task<ActionResponse<string>> EliminarExamen(int IdExamen)
    {
        ActionResponse<string> actionResponse = new()
        {
            WasSuccess = false,
            Message = string.Empty,
            Result = null
        };
        if (_opcion == 1)
        {
            try
            {
                using SqlConnection con = new(cadenaConexion);
                con.Open();
                using SqlCommand cmd = new("spEliminar", con);
                cmd.CommandType = CommandType.StoredProcedure;

                var parms = new SqlParameter[1]
                {
                    new("@idExamen",value : IdExamen)
                };

                cmd.Parameters.AddRange(parms);

                var responseBD = cmd.ExecuteNonQuery();
                if (responseBD > 0)
                {
                    actionResponse = new ActionResponse<string>
                    {
                        WasSuccess = true,
                        Message = string.Empty,
                        Result = "Datos Eliminados Correctamente"
                    };
                }
            }
            catch (Exception ex)
            {
                return new ActionResponse<string> { WasSuccess = false, Message = ex.Message };
            }
        }
        if (_opcion == 2)
        {
            using HttpClient client = new();
            try
            {
                HttpResponseMessage responseHttp = await client.DeleteAsync($"{ApiHost}/examen/{IdExamen}");
                if (responseHttp.IsSuccessStatusCode)
                {
                    var json = await responseHttp.Content.ReadAsStringAsync();
                    var opciones = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var apiData = JsonSerializer.Deserialize<ActionResponse<string>>(json, opciones);

                    if (apiData != null)
                    {
                        actionResponse = apiData;
                    }
                }
                else
                {
                    actionResponse.Message = $"Error API: {responseHttp.StatusCode}";
                }
            }
            catch (HttpRequestException ex)
            {
                return new ActionResponse<string> { WasSuccess = false, Message = ex.Message };
            }
        }

        return actionResponse!;
    }
    public async Task<ActionResponse<List<Examen>>> ConsultarExamen(Examen examen)
    {
        List<Examen> examenes = [];
        if (_opcion == 1)
        {
            try
            {
                using SqlConnection con = new(cadenaConexion);
                con.Open();
                using SqlCommand cmd = new("spConsultar", con);
                cmd.CommandType = CommandType.StoredProcedure;
                var parms = new SqlParameter[]
                {
                    new ("@Nombre",value : examen.Nombre),
                    new ("@Descipcion",value : examen.Descripcion)
                };
                cmd.Parameters.AddRange(parms);

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    examenes.Add(new Examen()
                    {
                        IdExamen = int.Parse(reader["Id"].ToString()!),
                        Nombre = reader["Nombre"].ToString()!,
                        Descripcion = reader["Nombre"].ToString()!,
                    });
                }
            }
            catch (Exception ex)
            {
                return new ActionResponse<List<Examen>> { WasSuccess = false, Message = ex.Message };
            }
        }
        if (_opcion == 2)
        {
            using HttpClient client = new();
            try
            {

                HttpResponseMessage response = await client.GetAsync($"{ApiHost}/examen");
                response.EnsureSuccessStatusCode();

                string responseBody = await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException ex)
            {
                return new ActionResponse<List<Examen>> { WasSuccess = false, Message = ex.Message };
            }
        }
        return new ActionResponse<List<Examen>> { WasSuccess = true, Result = examenes };

    }
    public async Task<ActionResponse<List<Examen>>> ConsultarTodos()
    {
        ActionResponse<List<Examen>> actionResponse = new()
        {
            WasSuccess = false,
            Message = string.Empty,
            Result = null
        };

        List<Examen> examenes = [];
        if (_opcion == 1)
        {
            try
            {
                using SqlConnection con = new(cadenaConexion);
                con.Open();
                using SqlCommand cmd = new("spConsultar", con);
                cmd.CommandType = CommandType.StoredProcedure;
                
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    examenes.Add(new Examen()
                    {
                        IdExamen = int.Parse(reader["Id"].ToString()!),
                        Nombre = reader["Nombre"].ToString()!,
                        Descripcion = reader["Nombre"].ToString()!,
                    });
                }

                actionResponse = new ActionResponse<List<Examen>>
                {
                    WasSuccess = true,
                    Result = examenes
                };
            }
            catch (Exception ex)
            {
                return new ActionResponse<List<Examen>> { WasSuccess = false, Message = ex.Message };
            }
        }
        if (_opcion == 2)
        {
            using HttpClient client = new();
            try
            {
                HttpResponseMessage responseHttp = await client.GetAsync($"{ApiHost}/examen");

                if (responseHttp.IsSuccessStatusCode)
                {
                    var json = await responseHttp.Content.ReadAsStringAsync();

                    var opciones = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var apiData = JsonSerializer.Deserialize<ActionResponse<List<Examen>>>(json, opciones);

                    if (apiData != null)
                    {
                        actionResponse = apiData;
                    }
                }
                else
                {
                    actionResponse.Message = $"Error API: {responseHttp.StatusCode}";
                }
            }
            catch (HttpRequestException ex)
            {
                return new ActionResponse<List<Examen>> { WasSuccess = false, Message = ex.Message };
            }
        }
        return actionResponse!;

    }

}
