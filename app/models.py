from datetime import date, datetime, timedelta

from flask_sqlalchemy import SQLAlchemy

db = SQLAlchemy()


class Product(db.Model):
    __tablename__ = "Product"
    id = db.Column(db.Integer, primary_key=True)
    name = db.Column(db.String(100), nullable=False)
    description = db.Column(db.String(500), nullable=False, default="")
    category = db.Column(db.String(50), nullable=False)
    brand = db.Column(db.String(50), nullable=False)
    price = db.Column(db.Integer, nullable=False)
    currency = db.Column(db.String(3), nullable=False, default="HUF")
    stock = db.Column(db.Integer, nullable=False)
    rating = db.Column(db.Float, nullable=False)
    createdAt = db.Column(db.Date, nullable=False, default=date.today)
    imageUrl = db.Column(db.String(300), nullable=False)
    sales = db.relationship("ProductSale", cascade="all, delete-orphan")

    def to_dict(self):
        data = {c.name: getattr(self, c.name) for c in self.__table__.columns}
        data["createdAt"] = self.createdAt.isoformat()
        return data


class ProductSale(db.Model):
    __tablename__ = "ProductSale"
    id = db.Column(db.Integer, primary_key=True)
    productId = db.Column(db.Integer, db.ForeignKey("Product.id"), nullable=False)
    quantity = db.Column(db.Integer, nullable=False)
    soldAt = db.Column(db.DateTime, nullable=False, default=datetime.now)
    customerId = db.Column(db.Integer, nullable=False)


def seed():
    if Product.query.first():
        return
    items = [("Fejhallgató", "Audio", 34990), ("Hangszóró", "Audio", 19990),
             ("Laptop", "Számítógép", 289990), ("Monitor", "Számítógép", 69990),
             ("Billentyűzet", "Periféria", 14990), ("Egér", "Periféria", 8990),
             ("Okostelefon", "Mobil", 159990), ("Tablet", "Mobil", 99990),
             ("Okosóra", "Viselhető", 49990), ("Webkamera", "Periféria", 12990),
             ("Router", "Hálózat", 24990), ("Pendrive", "Tárhely", 3990)]
    for i, (name, category, price) in enumerate(items, start=1):
        p = Product(name=name, description=f"{name} tesztadat.", category=category,
                    brand="ExampleTech", price=price, stock=10 + i, rating=4.5,
                    imageUrl=f"https://example.com/images/{i}.jpg")
        p.sales = [ProductSale(quantity=(i * 7) % 13 + 1, customerId=i,
                               soldAt=datetime.now() - timedelta(days=i))]
        db.session.add(p)
    db.session.commit()
