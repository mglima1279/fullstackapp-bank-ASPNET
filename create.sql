create database dbBank;

use dbBank;

create table "user"(
	id int identity(1,1) primary key,
	"name" varchar(150) not null,
	document varchar(14) not null unique,
	email varchar(255) not null unique,
	passwordHash varchar(60) not null,
	transactionPinHash varchar(60) not null,
	isActive bit not null,
	createdAt datetime default current_timestamp
);

create table account(
	id int identity(1,1) primary key,
	"user" int not null,
	foreign key("user") references "user"(id),
	balance decimal(8,2)
);

create table "transaction"(
	id int identity(1,1) primary key,
	fromAccount int not null,
	foreign key(fromAccount) references "account"(id),
	toAccount int not null,
	foreign key(toAccount) references "account"(id),
	"description" text not null,
	amount decimal(8,2) NOT NULL,
	createdAt datetime default current_timestamp
);