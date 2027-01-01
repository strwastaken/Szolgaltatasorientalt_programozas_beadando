import pytest

from app import create_app


def make_app():
    return create_app({"TESTING": True, "API_TOKEN": "test"})


def test_docs():
    client = make_app().test_client()
    assert client.get("/docs").status_code == 200
    assert b"/top10" in client.get("/openapi.yaml").data


def test_write_requires_token():
    client = make_app().test_client()
    assert client.post("/api/products", json={}).status_code == 401


def test_invalid_data():
    client = make_app().test_client()
    response = client.post("/api/products", json={}, headers={"Authorization": "Bearer test"})
    assert response.status_code == 400


def test_sqlite_rejected():
    with pytest.raises(RuntimeError):
        create_app({"SQLALCHEMY_DATABASE_URI": "sqlite://"})
