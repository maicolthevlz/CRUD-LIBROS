import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Libro } from '../models/libro'; // Asegúrate de que la ruta de tu interfaz coincida

@Injectable({
  providedIn: 'root'
})
export class LibroService {

  // URL corregida con el puerto definitivo de IIS Express (44378)
  private readonly apiUrl = 'https://localhost:44378/api/libros';

  constructor(private readonly http: HttpClient) { }

  // Obtener todos los libros
  obtenerLibros(): Observable<Libro[]> {
    return this.http.get<Libro[]>(this.apiUrl);
  }

  // Obtener un libro por ID
  obtenerLibro(id: number): Observable<Libro> {
    return this.http.get<Libro>(`${this.apiUrl}/${id}`);
  }

  // Crear un libro
  agregarLibro(libro: Libro): Observable<Libro> {
    return this.http.post<Libro>(this.apiUrl, libro);
  }

  // Actualizar un libro existente
  actualizarLibro(libro: Libro): Observable<Libro> {
    return this.http.put<Libro>(`${this.apiUrl}/${libro.Id ?? 0}`, libro);
  }

  // Eliminar un libro por ID
  eliminarLibro(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
