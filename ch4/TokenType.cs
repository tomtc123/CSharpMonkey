namespace Monkey;

public enum TokenType
{
    Illegal,
    Eof,

    Identifier,
    Integer,
    String,

    Assign, // =
    Plus, // +
    Minus, // -
    Bang, // !
    Star, // *
    Slash, // /

    Less, // <
    Greater, // >
    Equal, // ==
    NotEqual, // !=

    Comma, // ,
    Semicolon, // ;
    Colon,// :

    LeftParen, // (
    RightParen, // )
    LeftBrace, // {
    RightBrace, // }
    LeftBracket, // [
    RightBracket, // ]

    Function, // fn
    Let, // let
    True,
    False,
    If,
    Else,
    Return,
}