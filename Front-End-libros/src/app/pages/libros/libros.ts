import { Component, OnInit } from '@angular/core';
import { Libro } from '../../models/libro';
import { LibroService } from '../../services/libro';

@Component({
  selector: 'app-libros',
  standalone: false,
  templateUrl: './libros.html',
  styleUrls: ['./libros.css']
})
export class LibrosComponent implements OnInit {

  libros: Libro[] = [];

  mostrarFormulario = false;

  libroEditar: Libro | null = null;

  constructor(private readonly libroService: LibroService) { }

  ngOnInit(): void {
    this.cargarLibros();
  }

  cargarLibros(): void {

    this.libroService.obtenerLibros().subscribe({

      next: (data: Libro[]) => {

        this.libros = data;

      },

      error: (error: unknown) => {

        console.error(error);

      }

    });

  }

  nuevoLibro(): void {

    this.libroEditar = null;

    this.mostrarFormulario = true;

  }

  editarLibro(libro: Libro): void {

    this.libroEditar = { ...libro };

    this.mostrarFormulario = true;

  }

  guardarLibro(libro: Libro): void {

    if (this.libroEditar) {

      this.libroService.actualizarLibro(libro).subscribe({

        next: () => {

          this.cargarLibros();

          this.mostrarFormulario = false;

          this.libroEditar = null;

        },

        error: (err: unknown) => console.error(err)

      });

    }
    else {

      this.libroService.agregarLibro(libro).subscribe({

        next: () => {

          this.cargarLibros();

          this.mostrarFormulario = false;

        },

        error: (err: unknown) => console.error(err)

      });

    }

  }

  eliminarLibro(id: number): void {

    if (!confirm('¿Desea eliminar este libro?')) {

      return;

    }

    this.libroService.eliminarLibro(id).subscribe({

      next: () => {

        this.cargarLibros();

      },

      error: (err: unknown) => console.error(err)

    });

  }

}
