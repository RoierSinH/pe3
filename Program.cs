using System;
using System.Collections.Generic;
using tarea2.application;
using tarea2.core.entitie;

// Create an instance of the student service
var estudiantesService = new EstudiantesService();

// Get the list of all students
List<estudiantes> listaDeEstudiantes = estudiantesService.obtener_todos();

// Display the list of students in the console
Console.WriteLine("Listado completo de alumnos:");
foreach (var estudiante in listaDeEstudiantes)
{
    Console.WriteLine($"Nombre: {estudiante.nombre}, Edad: {estudiante.edad}, Carrera: {estudiante.carrera}, Cuatrimestre: {estudiante.cuatrimestre}, Matrícula: {estudiante.matricula}");
}

