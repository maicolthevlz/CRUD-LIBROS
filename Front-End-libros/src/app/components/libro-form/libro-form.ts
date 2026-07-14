import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Libro } from '../../models/libro';

@Component({
  selector: 'app-libro-form',
  standalone: false,
  templateUrl: './libro-form.html',
  styleUrls: ['./libro-form.css']
})
export class LibroFormComponent implements OnChanges {

  @Input() libroEditar: Libro | null = null;

  @Output() guardar = new EventEmitter<Libro>();

  formulario: FormGroup;

  constructor(private readonly fb: FormBuilder) {

    this.formulario = this.fb.group({

      Id: [0],
      Titulo: ['', Validators.required],
      Autor: ['', Validators.required],
      Precio: [0, [Validators.required, Validators.min(1)]]

    });

  }

  ngOnChanges(changes: SimpleChanges): void {

    if (this.libroEditar) {

      this.formulario.patchValue(this.libroEditar);

    } else {

      this.formulario.reset({
        Id: 0,
        Titulo: '',
        Autor: '',
        Precio: 0
      });

    }

  }

  guardarLibro(): void {

    if (this.formulario.invalid) {

      this.formulario.markAllAsTouched();
      return;

    }

    this.guardar.emit(this.formulario.value);

  }

}
