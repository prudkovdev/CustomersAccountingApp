using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CustomersAccountingApp.Forms
{
    public partial class CaptchaForm : Form
    {
        const int GRID_SIZE = 3; // 3x3
        const int IMAGE_SIZE = 300;

        List<PuzzlePiece> pieces = new List<PuzzlePiece>();
        PuzzlePiece draggedPiece = null;
        Point dragOffset;

        public bool isCompleted = false;

        public CaptchaForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.ClientSize = new Size(IMAGE_SIZE + 20, IMAGE_SIZE + 60);

            GenerateCaptcha();
        }

        void GenerateCaptcha()
        {
            Bitmap source = new Bitmap("captcha.jpg");
            int pieceSize = IMAGE_SIZE / GRID_SIZE;

            pieces.Clear();

            for (int y = 0; y < GRID_SIZE; y++)
            {
                for (int x = 0; x < GRID_SIZE; x++)
                {
                    Bitmap part = new Bitmap(pieceSize, pieceSize);
                    using (Graphics g = Graphics.FromImage(part))
                    {
                        g.DrawImage(
                            source,
                            new Rectangle(0, 0, pieceSize, pieceSize),
                            new Rectangle(x * pieceSize, y * pieceSize, pieceSize, pieceSize),
                            GraphicsUnit.Pixel
                        );
                    }

                    pieces.Add(new PuzzlePiece
                    {
                        Image = part,
                        CorrectPosition = new Point(x * pieceSize, y * pieceSize)
                    });
                }
            }

            // Перемешиваем
            Random rnd = new Random();
            pieces = pieces.OrderBy(_ => rnd.Next()).ToList();

            // Назначаем случайные позиции
            int index = 0;
            foreach (var p in pieces)
            {
                int x = (index % GRID_SIZE) * pieceSize;
                int y = (index / GRID_SIZE) * pieceSize;
                p.CurrentPosition = new Point(x, y);
                p.Bounds = new Rectangle(p.CurrentPosition, new Size(pieceSize, pieceSize));
                index++;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            foreach (var p in pieces)
            {
                e.Graphics.DrawImage(p.Image, p.Bounds);
                e.Graphics.DrawRectangle(Pens.Black, p.Bounds);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            draggedPiece = pieces.LastOrDefault(p => p.Bounds.Contains(e.Location));
            if (draggedPiece != null)
            {
                dragOffset = new Point(
                    e.X - draggedPiece.Bounds.X,
                    e.Y - draggedPiece.Bounds.Y
                );
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (draggedPiece != null)
            {
                draggedPiece.CurrentPosition = new Point(
                    e.X - dragOffset.X,
                    e.Y - dragOffset.Y
                );
                draggedPiece.Bounds = new Rectangle(
                    draggedPiece.CurrentPosition,
                    draggedPiece.Bounds.Size
                );
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (draggedPiece != null)
            {
                SnapToGrid(draggedPiece);
                draggedPiece = null;

                if (CheckSolved())
                {
                    MessageBox.Show("Капча пройдена ✔");
                    isCompleted = true;
                    this.Close();
                }
            }
        }

        void SnapToGrid(PuzzlePiece piece)
        {
            int size = IMAGE_SIZE / GRID_SIZE;

            int x = Convert.ToInt32(Math.Round(piece.Bounds.X / (float)size) * size);
            int y = Convert.ToInt32(Math.Round(piece.Bounds.Y / (float)size) * size);

            piece.CurrentPosition = new Point(x, y);
            piece.Bounds = new Rectangle(piece.CurrentPosition, piece.Bounds.Size);
        }

        bool CheckSolved()
        {
            return pieces.All(p =>
                Math.Abs(p.CurrentPosition.X - p.CorrectPosition.X) < 5 &&
                Math.Abs(p.CurrentPosition.Y - p.CorrectPosition.Y) < 5
            );
        }
    }

    class PuzzlePiece
    {
        public Bitmap Image;
        public Point CorrectPosition;
        public Point CurrentPosition;
        public Rectangle Bounds;
    }
}