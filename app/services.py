from datetime import date

from sqlalchemy import func

from .models import db, Product, ProductSale


def validate(data):
    if not isinstance(data, dict):
        raise ValueError("JSON objektum szükséges")
    result = {}
    for field, limit in [("name", 100), ("category", 50), ("brand", 50), ("imageUrl", 300)]:
        value = data.get(field)
        if not isinstance(value, str) or not value.strip() or len(value) > limit:
            raise ValueError(f"{field}: kötelező, legfeljebb {limit} karakter")
        result[field] = value.strip()
    if not result["imageUrl"].startswith(("http://", "https://")):
        raise ValueError("imageUrl: URL legyen (http...)")

    result["description"] = str(data.get("description") or "")[:500]
    result["currency"] = str(data.get("currency") or "HUF").upper()
    if len(result["currency"]) != 3:
        raise ValueError("currency: 3 betűs kód")

    price, stock, rating = data.get("price"), data.get("stock"), data.get("rating")
    if type(price) is not int or not 0 < price <= 100_000_000:
        raise ValueError("price: 0-nál nagyobb egész szám")
    if type(stock) is not int or not 0 <= stock <= 1_000_000:
        raise ValueError("stock: nem negatív egész szám")
    if type(rating) not in (int, float) or not 0 <= rating <= 5:
        raise ValueError("rating: 0 és 5 közötti szám")
    result.update(price=price, stock=stock, rating=rating)

    if data.get("createdAt"):
        try:
            result["createdAt"] = date.fromisoformat(data["createdAt"])
        except (ValueError, TypeError):
            raise ValueError("createdAt: ÉÉÉÉ-HH-NN formátum")
    return result


def list_products():
    return [p.to_dict() for p in Product.query.all()]


def top10():
    sold = func.sum(ProductSale.quantity)
    rows = (db.session.query(Product, sold)
            .join(ProductSale)
            .group_by(Product.id)
            .order_by(sold.desc(), Product.id)
            .limit(10).all())
    return [{**p.to_dict(), "sold": int(total)} for p, total in rows]


def get_product(product_id):
    p = db.session.get(Product, product_id)
    if p is None:
        raise LookupError("Nincs ilyen termék")
    return p


def create_product(data):
    p = Product(**validate(data))
    db.session.add(p)
    db.session.commit()
    return p.to_dict()


def update_product(product_id, data):
    p = get_product(product_id)
    for key, value in validate(data).items():
        setattr(p, key, value)
    db.session.commit()
    return p.to_dict()


def delete_product(product_id):
    db.session.delete(get_product(product_id))
    db.session.commit()
