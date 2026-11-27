using System.Net.Http.Json;

namespace ClinicApi.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using HttpClient client = new HttpClient();

            try
            {
                // =================================
                // 1. GET: قراءة المرضى
                // =================================

                HttpResponseMessage response =
                    await client.GetAsync(
                        "https://localhost:7029/api/Patients" +
                        "?pageNumber=1&pageSize=10"
                    );

                if (response.IsSuccessStatusCode)
                {
                    List<PatientDto>? patients =
                        await response.Content
                            .ReadFromJsonAsync<List<PatientDto>>();

                    if (patients is not null)
                    {
                        foreach (PatientDto patient in patients)
                        {
                            Console.WriteLine(
                                $"Id: {patient.Id}, " +
                                $"Name: {patient.FullName}, " +
                                $"Age: {patient.Age}"
                            );
                        }
                    }
                }
                else
                {
                    Console.WriteLine(
                        $"GET failed: {response.StatusCode}"
                    );
                }

                // =================================
                // 2. POST: إضافة مريض
                // اكتب الكود هنا بالضبط
                // =================================

                var newPatient = new CreatePatientDto
                {
                    Name = "Youssef",
                    Age = 27
                };

                HttpResponseMessage postResponse =
                    await client.PostAsJsonAsync(
                        "https://localhost:7029/api/Patients",
                        newPatient
                    );

                if (postResponse.IsSuccessStatusCode)
                {
                    Console.WriteLine(
                        $"Patient created: {postResponse.StatusCode}"
                    );

                    PatientDto? createdPatient =
                        await postResponse.Content
                            .ReadFromJsonAsync<PatientDto>();

                    if (createdPatient is not null)
                    {
                        Console.WriteLine(
                            $"Created Patient: " +
                            $"{createdPatient.Id}, " +
                            $"{createdPatient.FullName}, " +
                            $"{createdPatient.Age}"
                        );
                    }
                }
                else
                {
                    Console.WriteLine(
                        $"POST failed: {postResponse.StatusCode}"
                    );

                    string error =
                        await postResponse.Content.ReadAsStringAsync();

                    Console.WriteLine(error);
                }
            }
            catch (HttpRequestException exception)
            {
                Console.WriteLine(
                    "Could not connect to Clinic API."
                );

                Console.WriteLine(exception.Message);
            }
            Console.ReadKey();
        }
    }
}