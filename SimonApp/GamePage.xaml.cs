public partial class GamePage : ContentPage
{
    private GameViewModel VM => BindingContext as GameViewModel;

    public GamePage(GameViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        // жесты
        Btn0.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => VM?.ButtonCommand.Execute(0)) });
        Btn1.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => VM?.ButtonCommand.Execute(1)) });
        Btn2.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => VM?.ButtonCommand.Execute(2)) });
        Btn3.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => VM?.ButtonCommand.Execute(3)) });

        // анимация и звук
        VM.RequestFlash += async idx =>
        {
            Frame frame = idx switch
            {
                0 => Btn0,
                1 => Btn1,
                2 => Btn2,
                3 => Btn3,
                _ => Btn0
            };

            var sound = App.Current.Services.GetService<SoundService>();
            sound?.PlayTone(idx);

            await Task.WhenAll(frame.ScaleTo(1.15, 120), frame.FadeTo(0.6, 120));
            await Task.WhenAll(frame.ScaleTo(1.0, 120), frame.FadeTo(1.0, 120));
        };
    }
}
