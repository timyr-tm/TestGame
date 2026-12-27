using TestGame.Api.Math;

namespace TestGame.Game.Math;

public static class ColorExtensions {
    extension(Color self) {
        public Godot.Color ToColor() => new(self);
    }

    extension(Godot.Color self) {
        public Color ToColor() => self.ToRgba32();
    }
}