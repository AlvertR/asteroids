  En código, la clave es guardar la velocidad como un vector separado del ángulo:

  // Rotación
  if (izquierda) angulo -= velocidadRotacion * dt;
  if (derecha)   angulo += velocidadRotacion * dt;

  // El propulsor modifica la velocidad, no la posición
  if (arriba)
  {
      velocidad.X += MathF.Cos(angulo) * aceleracion * dt;
      velocidad.Y += MathF.Sin(angulo) * aceleracion * dt;
  }

  // Fricción ligera
  velocidad *= MathF.Exp(-friccion * dt);

  // La posición siempre avanza con la velocidad
  posicion += velocidad * dt;

  // Bordes envolventes
  if (posicion.X < 0) posicion.X += anchoPantalla;
  if (posicion.X > anchoPantalla) posicion.X -= anchoPantalla;
  if (posicion.Y < 0) posicion.Y += altoPantalla;
  if (posicion.Y > altoPantalla) posicion.Y -= altoPantalla;
