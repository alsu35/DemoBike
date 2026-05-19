
create table account (
    id_account serial primary key,
    full_name text not null,
    email text unique not null,
    password text not null,
    role text default 'Авторизированный клиент'
);

create table product (
    id serial primary key,
    article text unique not null,
    name text not null,
    unit text default 'шт.',
    price numeric not null,
    supplier text,
    manufacturer text,
    category text,
    discount integer default 0,
    stock integer default 0,
    description text,
    image text
);

create table pickup_point (
    id serial primary key,
    address text not null
);

create table "order" (
    id serial primary key,
    order_number integer not null,
    article text,
    order_date date,
    delivery_date date,
    pickup_point_id integer references pickup_point(id),
    client_id integer references account(id_account),
    pickup_code text,
    status text default 'Новый'
);
--2 вариант
create table account (
    id_account serial primary key,
    full_name text not null,
    email text unique not null,
    password text not null,
    role text default 'Авторизированный клиент'
);

create table product (
    id serial primary key,
    article text unique not null,
    name text not null,
    unit text default 'шт.',
    price numeric not null,
    supplier text,
    manufacturer text,
    category text,
    discount integer default 0,
    stock integer default 0,
    description text,
    image text
);

create table pickup_point (
    id serial primary key,
    address text not null
);

create table "order" (
    id serial primary key,
    order_number integer not null,
    order_date date,
    delivery_date date,
    pickup_point_id integer references pickup_point(id),
    client_id integer references account(id_account),
    pickup_code text,
    status text default 'Новый'
);

create table articles_order(
	id serial primary key,
    product_id integer references product(id),
    order_id integer references "order"(id)
)

















