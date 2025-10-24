# 环境
1. 安装.NET SDK 8.0.+
以管理员权限运行PowerShell,执行代码
```
./sdk-install.ps1
```
2. 用Visual Studio 2022/Rider打开Monkey.sln

# Chapter 1
chapter 1 test output:
```shell
Hello mrnugget! This is the Monkey programming language!
Fell free to type in commands

<< let add = fn(x+y){return x+y;}  
Token(Let, 'let', 1:1)
Token(Identifier, 'add', 1:5)
Token(Assign, '=', 1:9)
Token(Function, 'fn', 1:11)
Token(LeftParen, '(', 1:13)
Token(Identifier, 'x', 1:14)
Token(Plus, '+', 1:15)
Token(Identifier, 'y', 1:16)
Token(RightParen, ')', 1:17)
Token(LeftBrace, '{', 1:18)
Token(Return, 'return', 1:19)
Token(Identifier, 'x', 1:26)
Token(Plus, '+', 1:27)
Token(Identifier, 'y', 1:28)
Token(Semicolon, ';', 1:29)
Token(RightBrace, '}', 1:30)
Token(Eof, '', 1:31)
<<


```