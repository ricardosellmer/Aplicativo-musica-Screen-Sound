Banda bringMeTheHorizon = new Banda("Bring Me The Horizon");

Album albumdoBringMe = new Album("That's the spirit");

Musica musica1 = new Musica(bringMeTheHorizon, "Drown")
{
    Duracao = 220,
    Disponivel = true,
    //Genero = "Metal",
};

Musica musica2 = new Musica(bringMeTheHorizon, "Throne")
{
    Duracao = 191,
    Disponivel = true,
    //Genero = "Metal",
};


Musica musica3 = new Musica(bringMeTheHorizon, "True friends")
{
    Duracao = 232,
    Disponivel = true,
    //Genero = "Metal",
};


Musica musica4 = new Musica(bringMeTheHorizon, "Doomed")
{
    Duracao = 274,
    Disponivel = true,
    //Genero = "Metal",
};


Musica musica5 = new Musica(bringMeTheHorizon, "Happy song")
{
    Duracao = 239,
    Disponivel = true,
    //Genero = "Metal",
};


Musica musica6 = new Musica(bringMeTheHorizon, "Follow you")
{
    Duracao = 231,
    Disponivel = true,
    //Genero = "Metal",
};


Musica musica7 = new Musica(bringMeTheHorizon, "Avalanche")
{
    Duracao = 262,
    Disponivel = true,
    //Genero = "Metal",
};

Musica musica8 = new Musica(bringMeTheHorizon, "Run")
{
    Duracao = 244,
    Disponivel = true,
    //Genero = "Metal",
};

Musica musica9 = new Musica(bringMeTheHorizon, "Oh no")
{
    Duracao = 300,
    Disponivel = true,
    //Genero = "Metal",
};

Musica musica10 = new Musica(bringMeTheHorizon, "What you need")
{
    Duracao = 252,
    Disponivel = false,
    //Genero = "Metal",
};

Musica musica11 = new Musica(bringMeTheHorizon, "Blasphemy")
{
    Duracao = 275,
    Disponivel = false,
    //Genero = "Metal",
};

albumdoBringMe.AdicionarMusica(musica1);
albumdoBringMe.AdicionarMusica(musica2);
albumdoBringMe.AdicionarMusica(musica3);
albumdoBringMe.AdicionarMusica(musica4);
albumdoBringMe.AdicionarMusica(musica5);
albumdoBringMe.AdicionarMusica(musica6);
albumdoBringMe.AdicionarMusica(musica7);
albumdoBringMe.AdicionarMusica(musica8);
albumdoBringMe.AdicionarMusica(musica9);
albumdoBringMe.AdicionarMusica(musica10);
albumdoBringMe.AdicionarMusica(musica11);
albumdoBringMe.ExibirMusicasDoAlbum();

musica1.ExibirFichaTecnica();
musica2.ExibirFichaTecnica();
musica3.ExibirFichaTecnica();
musica4.ExibirFichaTecnica();
musica5.ExibirFichaTecnica();
musica6.ExibirFichaTecnica();
musica7.ExibirFichaTecnica();
musica8.ExibirFichaTecnica();
musica9.ExibirFichaTecnica();
musica10.ExibirFichaTecnica();
musica11.ExibirFichaTecnica();
bringMeTheHorizon.AdicionarAlbum(albumdoBringMe);
bringMeTheHorizon.ExibirDiscografia();

